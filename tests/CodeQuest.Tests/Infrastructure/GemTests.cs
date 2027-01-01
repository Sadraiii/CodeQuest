using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Content.Exercises;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public class GemTests
{
    private static readonly DateTimeOffset Start = new(2026, 11, 30, 15, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<TestDatabase> NewHeroAsync(FixedTimeProvider clock)
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, clock);
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        return db;
    }

    private static async Task ClearPythonLessonsAsync(TestDatabase db, int count)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var lessons = await context.Lessons.Include(l => l.Question).Where(l => l.Track!.Slug == "python").OrderBy(l => l.Order).Take(count).ToListAsync(Ct);
        foreach (var lesson in lessons)
        {
            Assert.True((await db.Get<IGameService>().AnswerLessonAsync(lesson.Id, lesson.Question!.CorrectIndex, 0, Ct)).Correct);
        }
    }

    private static async Task SetGemsAsync(TestDatabase db, int gems)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        await context.Learners.ExecuteUpdateAsync(s => s.SetProperty(l => l.Gems, gems), Ct);
    }

    [Fact]
    public async Task Every_region_is_split_into_chapters_of_three_lessons_with_a_chest_each()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Start));

        var chests = await db.Get<IGameService>().GetChestsAsync(Ct);

        // 18 + 16 + 12 + 12 + (13 + 5) + (12 + 5) + 13 + 13 + 13 + 13 + 13 + 14 + 13 + 13 lessons → 6 + 6 + 4 + 4 + 7 + 6 + 5 + 5 + 5 + 5 + 5 + 5 + 5 + 5 chapters; the last chapter of a region can be short.
        Assert.Equal(73, chests.Count);
        // The short last chapter of a region stays as it was: the deeper map starts a chapter of its own.
        Assert.Single(chests.Single(c => c.TrackSlug == "cybersecurity" && c.Chapter == 5).LessonTitles);
        Assert.All(chests, c => Assert.InRange(c.LessonTitles.Count, 1, GemRules.ChapterSize));
        Assert.DoesNotContain(chests, c => c.Ready || c.Opened);
    }

    [Fact]
    public async Task A_chest_opens_once_after_its_chapter_is_cleared_and_pays_gold_and_gems()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Start));
        var game = db.Get<IGameService>();

        await ClearPythonLessonsAsync(db, 2);
        Assert.False((await game.OpenChestAsync("python", 1, Ct)).Success);

        await ClearPythonLessonsAsync(db, 3);
        Assert.True((await game.GetChestsAsync(Ct)).Single(c => c.TrackSlug == "python" && c.Chapter == 1).Ready);
        var hero = await db.Get<IHeroService>().GetHeroAsync(Ct);

        var opened = await game.OpenChestAsync("python", 1, Ct);

        Assert.True(opened.Success);
        Assert.Contains(opened.Outcome.Events, e => e is RewardGained { Gold: GemRules.ChestGold, Gems: GemRules.ChestGems });
        var after = await db.Get<IHeroService>().GetHeroAsync(Ct);
        Assert.Equal(hero.Gems + GemRules.ChestGems, after.Gems);
        Assert.True((await game.GetChestsAsync(Ct)).Single(c => c.TrackSlug == "python" && c.Chapter == 1).Opened);
        Assert.False((await game.OpenChestAsync("python", 1, Ct)).Success);
        Assert.False((await game.OpenChestAsync("python", 9, Ct)).Success);
    }

    [Fact]
    public async Task Streak_freezes_cost_gems_are_capped_and_save_a_missed_day()
    {
        var clock = new FixedTimeProvider(Start);
        await using var db = await NewHeroAsync(clock);
        var game = db.Get<IGameService>();
        await ClearPythonLessonsAsync(db, 1); // a 1-day streak

        Assert.False((await game.BuyStreakFreezeAsync(Ct)).Success);
        await SetGemsAsync(db, 10);
        Assert.True((await game.BuyStreakFreezeAsync(Ct)).Success);
        Assert.True((await game.BuyStreakFreezeAsync(Ct)).Success);
        Assert.False((await game.BuyStreakFreezeAsync(Ct)).Success);
        var hero = await db.Get<IHeroService>().GetHeroAsync(Ct);
        Assert.Equal(10 - (2 * GemRules.StreakFreezeCost), hero.Gems);
        Assert.Equal(2, hero.StreakFreezes);

        // Skip a whole day: the streak is still shown, and practising uses one freeze to keep it.
        clock.Now = Start.AddDays(2);
        Assert.Equal(1, (await db.Get<IHeroService>().GetHeroAsync(Ct)).Streak.Days);
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var second = await context.Lessons.Include(l => l.Question).SingleAsync(l => l.Track!.Slug == "python" && l.Order == 2, Ct);
        var answer = await game.AnswerLessonAsync(second.Id, second.Question!.CorrectIndex, 0, Ct);

        Assert.Contains(answer.Outcome.Events, e => e is StreakSaved { FreezesUsed: 1, FreezesLeft: 1 });
        hero = await db.Get<IHeroService>().GetHeroAsync(Ct);
        Assert.Equal(2, hero.Streak.Days);
        Assert.Equal(1, hero.StreakFreezes);
    }

    [Fact]
    public async Task A_code_task_pays_a_gem_and_peeking_early_costs_one_and_the_xp()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Start));
        var challenges = db.Get<IChallengeService>();
        var runtime = (await db.Get<ICodeRunner>().GetRuntimesAsync(Ct)).Single(r => r.Language == CodeLanguage.Python);
        Assert.SkipUnless(runtime.Available, runtime.Description);

        var first = LessonExerciseCatalog.For("python", "hello-python")!;
        var cleared = await challenges.SubmitAsync(first.Slug, first.Solution, Ct);
        Assert.Contains(cleared.Outcome.Events, e => e is RewardGained { Gems: GemRules.CodeTaskGems });
        Assert.Equal(1, (await db.Get<IHeroService>().GetHeroAsync(Ct)).Gems);

        var second = LessonExerciseCatalog.For("python", "loops")!;
        Assert.False((await challenges.RevealSolutionAsync(second.Slug, cancellationToken: Ct)).Success);
        Assert.True((await challenges.RevealSolutionAsync(second.Slug, spendGem: true, Ct)).Success);
        Assert.Equal(0, (await db.Get<IHeroService>().GetHeroAsync(Ct)).Gems);
        Assert.Equal(second.Solution, (await challenges.GetChallengeAsync(second.Slug, Ct))!.Solution);
        Assert.False((await challenges.RevealSolutionAsync(LessonExerciseCatalog.For("python", "functions")!.Slug, spendGem: true, Ct)).Success);

        var peeked = await challenges.SubmitAsync(second.Slug, second.Solution, Ct);
        Assert.True(peeked.FirstClear);
        Assert.DoesNotContain(peeked.Outcome.Events, e => e is RewardGained);
    }

    [Fact]
    public async Task Peeking_at_the_same_solution_twice_costs_one_gem()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Start));
        await SetGemsAsync(db, 3);
        var challenges = db.Get<IChallengeService>();

        Assert.True((await challenges.RevealSolutionAsync("xp-to-level", spendGem: true, Ct)).Success);
        Assert.True((await challenges.RevealSolutionAsync("xp-to-level", spendGem: true, Ct)).Success);

        Assert.Equal(3 - GemRules.SolutionPeekCost, (await db.Get<IHeroService>().GetHeroAsync(Ct)).Gems);
    }
}
