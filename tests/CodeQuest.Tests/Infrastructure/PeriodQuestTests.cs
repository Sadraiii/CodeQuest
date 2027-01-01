using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public sealed class PeriodQuestTests
{
    // A Thursday, so the week began on the 28th of December and the month on the 1st.
    private static readonly DateTimeOffset Thursday = new(2026, 12, 31, 12, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(2026, 12, 28, 28)]
    [InlineData(2026, 12, 31, 28)]
    [InlineData(2027, 1, 3, 28)]
    [InlineData(2027, 1, 4, 4)]
    public void A_week_starts_on_Monday(int year, int month, int day, int monday) =>
        Assert.Equal(monday, QuestPeriods.WeekStart(new DateOnly(year, month, day)).Day);

    [Fact]
    public async Task Weekly_and_monthly_quests_count_this_round_only_and_can_be_claimed_again_in_the_next()
    {
        var time = new FixedTimeProvider(Thursday);
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, time);
        var game = db.Get<IGameService>();
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var lessons = await context.Lessons.Include(l => l.Question)
            .Where(l => l.Track!.Slug == "python").OrderBy(l => l.Order).Take(5).ToListAsync(Ct);
        foreach (var lesson in lessons)
        {
            await game.AnswerLessonAsync(lesson.Id, lesson.Question!.CorrectIndex, 0, Ct);
        }

        var quest = await Quest("new-ground");
        Assert.Equal(5, quest.Progress);
        Assert.Equal(1, (await Quest("four-days")).Progress);
        Assert.True((await game.ClaimQuestAsync(quest.Id, Ct)).Success);
        Assert.False((await game.ClaimQuestAsync(quest.Id, Ct)).Success);
        Assert.Contains("quest:new-ground:2026-12-28", await context.Rewards.Select(r => r.SourceKey).ToListAsync(Ct));

        // The next Monday: nothing carries over, and the month has turned too.
        time.Now = new DateTimeOffset(2027, 1, 4, 9, 0, 0, TimeSpan.Zero);
        var next = await Quest("new-ground");
        Assert.Equal(0, next.Progress);
        Assert.False(next.IsClaimed);
        Assert.Equal(0, (await Quest("month-of-lessons")).Progress);

        async Task<CodeQuest.Core.Dashboard.QuestStatusView> Quest(string slug)
        {
            var id = (await context.Quests.AsNoTracking().SingleAsync(q => q.Slug == slug, Ct)).Id;
            return (await game.GetQuestBoardAsync(Ct)).Single(q => q.Id == id);
        }
    }

    [Fact]
    public async Task A_quest_with_too_little_left_to_finish_it_is_not_offered()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(Thursday));
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var learner = await context.Learners.SingleAsync(Ct);
        // Every lesson but four was cleared long ago.
        var ids = await context.Lessons.Select(l => l.Id).ToListAsync(Ct);
        context.LessonCompletions.AddRange(ids.Skip(4).Select(id =>
            new LessonCompletion { LearnerId = learner.Id, LessonId = id, CompletedAtUtc = Thursday.UtcDateTime.AddYears(-1) }));
        await context.SaveChangesAsync(Ct);

        var titles = (await db.Get<IGameService>().GetQuestBoardAsync(Ct)).Select(q => q.Title).ToList();

        Assert.DoesNotContain("New ground", titles);
        Assert.DoesNotContain("A month of lessons", titles);
        Assert.Contains("Hands on", titles);
    }

    [Fact]
    public async Task Hidden_achievements_say_nothing_until_earned_and_a_region_needs_its_boss()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(Thursday));
        var heroes = db.Get<IHeroService>();
        Assert.True((await heroes.CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);

        var all = await heroes.GetAchievementsAsync(Ct);
        Assert.Equal(4, all.Count(a => a.Hidden));
        Assert.All(all.Where(a => a.Hidden), a => Assert.Equal("Hidden achievement", a.Name));
        Assert.DoesNotContain(all, a => a.Name == "Stubborn");

        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var learner = await context.Learners.SingleAsync(Ct);
        var lessons = await context.Lessons.Where(l => l.Track!.Slug == "python").OrderBy(l => l.Order).Select(l => new { l.Id, l.Slug }).ToListAsync(Ct);
        var region = MapAreas.Split("python", lessons, l => l.Slug).Region;
        context.LessonCompletions.AddRange(region.Select(l =>
            new LessonCompletion { LearnerId = learner.Id, LessonId = l.Id, CompletedAtUtc = Thursday.UtcDateTime }));
        await context.SaveChangesAsync(Ct);
        Assert.False((await heroes.GetAchievementsAsync(Ct)).Single(a => a.Name == "No tabs were harmed").Progress >= 1);

        var boss = await context.Bosses.SingleAsync(b => b.Slug == "indentation-hydra", Ct);
        context.BossVictories.Add(new BossVictory { LearnerId = learner.Id, BossId = boss.Id, HeartsLeft = BattleRules.HeroHearts, DefeatedAtUtc = Thursday.UtcDateTime });
        await context.SaveChangesAsync(Ct);
        var after = await heroes.GetAchievementsAsync(Ct);
        Assert.Equal(1, after.Single(a => a.Name == "No tabs were harmed").Progress);
    }
}
