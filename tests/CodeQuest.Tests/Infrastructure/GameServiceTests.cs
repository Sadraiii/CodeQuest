using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public class GameServiceTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<TestDatabase> NewHeroAsync(HeroClass heroClass = HeroClass.CodeMage, FixedTimeProvider? clock = null)
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, clock ?? new FixedTimeProvider(new DateTimeOffset(2026, 11, 28, 15, 0, 0, TimeSpan.Zero)));
        var created = await db.Get<IHeroService>().CreateHeroAsync("Ada", heroClass, Ct);
        Assert.True(created.Success);
        return db;
    }

    private static async Task<(int LessonId, int Correct)> LessonAsync(TestDatabase db, string track, string slug)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var lesson = await context.Lessons.Include(l => l.Question).SingleAsync(l => l.Track!.Slug == track && l.Slug == slug, Ct);
        return (lesson.Id, lesson.Question!.CorrectIndex);
    }

    /// <summary>Clears the next <paramref name="count"/> lessons in a track, answering correctly first time.</summary>
    private static async Task ClearAsync(TestDatabase db, string track, int count)
    {
        var game = db.Get<IGameService>();
        var tracks = await db.Get<CodeQuest.Core.Tracks.ITrackService>().GetTracksAsync(Ct);
        foreach (var lesson in tracks.Single(t => t.Progress.Slug == track).Lessons.Where(l => !l.IsCompleted).Take(count))
        {
            var (id, correct) = await LessonAsync(db, track, lesson.Lesson.Slug);
            Assert.True((await game.AnswerLessonAsync(id, correct, 0, Ct)).LessonCleared);
        }
    }

    [Fact]
    public void Every_lesson_in_the_curriculum_has_a_well_formed_question()
    {
        var bank = QuestionBank.Create();
        var lessons = CurriculumSeed.CreateTracks().SelectMany(t => t.Lessons.Select(l => $"{t.Slug}/{l.Slug}")).ToList();

        Assert.Equal(lessons.Order(), bank.Keys.Order());
        Assert.All(bank.Values, q =>
        {
            Assert.Equal(4, q.Options.Count);
            Assert.Equal(4, q.Options.Distinct().Count());
            Assert.InRange(q.CorrectIndex, 0, 3);
            Assert.False(string.IsNullOrWhiteSpace(q.Hint));
            Assert.False(string.IsNullOrWhiteSpace(q.Explanation));
        });
    }

    [Fact]
    public async Task A_new_learner_must_create_a_hero_with_a_valid_name_and_class()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(DateTimeOffset.UnixEpoch));
        var heroes = db.Get<IHeroService>();

        Assert.False((await heroes.GetHeroAsync(Ct)).IsCreated);
        Assert.False((await heroes.CreateHeroAsync("   ", HeroClass.CodeMage, Ct)).Success);
        Assert.False((await heroes.CreateHeroAsync("Ada", HeroClass.None, Ct)).Success);
        Assert.True((await heroes.CreateHeroAsync(" Ada ", HeroClass.ApiRanger, Ct)).Success);
        Assert.False((await heroes.CreateHeroAsync("Again", HeroClass.CodeMage, Ct)).Success);

        var hero = await heroes.GetHeroAsync(Ct);
        Assert.Equal("Ada", hero.Name);
        Assert.Equal(HeroClass.ApiRanger, hero.Class);
    }

    [Fact]
    public async Task Wrong_answers_give_hints_then_reveal_and_halve_the_reward()
    {
        await using var db = await NewHeroAsync(HeroClass.SharpKnight);
        var game = db.Get<IGameService>();
        var (id, correct) = await LessonAsync(db, "python", "hello-python");
        var wrong = (correct + 1) % 4;

        var first = await game.AnswerLessonAsync(id, wrong, 0, Ct);
        Assert.False(first.Correct);
        Assert.NotNull(first.Hint);
        Assert.Null(first.CorrectIndex); // not revealed yet

        var second = await game.AnswerLessonAsync(id, wrong, first.Misses, Ct);
        Assert.Equal(correct, second.CorrectIndex); // revealed after two misses
        Assert.NotNull(second.Explanation);

        var cleared = await game.AnswerLessonAsync(id, correct, second.Misses, Ct);
        Assert.True(cleared.LessonCleared);
        var reward = Assert.IsType<RewardGained>(cleared.Outcome.Events[0]);
        Assert.Equal(25, reward.Xp); // half of 50, no class bonus for a Sharp Knight in Python
    }

    [Fact]
    public async Task Clearing_a_lesson_pays_out_starts_a_streak_and_unlocks_first_steps()
    {
        await using var db = await NewHeroAsync(HeroClass.CodeMage);
        var (id, correct) = await LessonAsync(db, "python", "hello-python");

        var result = await db.Get<IGameService>().AnswerLessonAsync(id, correct, 0, Ct);

        Assert.True(result.LessonCleared);
        Assert.Contains(result.Outcome.Events, e => e is RewardGained { Xp: 55, Gold: 16 }); // +10% Code Mage bonus, first-try gold
        Assert.Contains(result.Outcome.Events, e => e is AchievementUnlocked { Name: "First Steps" });

        var hero = await db.Get<IHeroService>().GetHeroAsync(Ct);
        Assert.Equal(55 + 20, hero.TotalXp); // lesson + First Steps
        Assert.Equal(16 + 10, hero.Gold);
        Assert.Equal(1, hero.Streak.Days);
    }

    [Fact]
    public async Task Locked_and_replayed_lessons_pay_nothing()
    {
        await using var db = await NewHeroAsync();
        var game = db.Get<IGameService>();
        var (lockedId, lockedCorrect) = await LessonAsync(db, "python", "loops");

        var locked = await game.AnswerLessonAsync(lockedId, lockedCorrect, 0, Ct);
        Assert.True(locked.Correct);
        Assert.False(locked.LessonCleared);
        Assert.Empty(locked.Outcome.Events);

        var (id, correct) = await LessonAsync(db, "python", "hello-python");
        await game.AnswerLessonAsync(id, correct, 0, Ct);
        var replay = await game.AnswerLessonAsync(id, correct, 0, Ct);
        Assert.False(replay.LessonCleared);
        Assert.Empty(replay.Outcome.Events);
    }

    [Fact]
    public async Task Daily_quests_can_be_claimed_once_when_complete()
    {
        await using var db = await NewHeroAsync();
        var game = db.Get<IGameService>();
        var warmUp = (await game.GetQuestBoardAsync(Ct)).Single(q => q.Title == "Warm-up");

        Assert.False((await game.ClaimQuestAsync(warmUp.Id, Ct)).Success);

        await ClearAsync(db, "python", 1);
        var claim = await game.ClaimQuestAsync(warmUp.Id, Ct);
        Assert.True(claim.Success);
        Assert.Contains(claim.Outcome.Events, e => e is RewardGained { Reason: "Quest: Warm-up" });

        Assert.False((await game.ClaimQuestAsync(warmUp.Id, Ct)).Success);
        Assert.True((await game.GetQuestBoardAsync(Ct)).Single(q => q.Id == warmUp.Id).IsClaimed);
    }

    [Fact]
    public async Task Daily_claims_reset_the_next_day()
    {
        var clock = new FixedTimeProvider(new DateTimeOffset(2026, 11, 28, 15, 0, 0, TimeSpan.Zero));
        await using var db = await NewHeroAsync(clock: clock);
        var game = db.Get<IGameService>();
        await ClearAsync(db, "python", 1);
        var warmUp = (await game.GetQuestBoardAsync(Ct)).Single(q => q.Title == "Warm-up");
        Assert.True((await game.ClaimQuestAsync(warmUp.Id, Ct)).Success);

        clock.Now = clock.Now.AddDays(1);

        var tomorrow = (await game.GetQuestBoardAsync(Ct)).Single(q => q.Id == warmUp.Id);
        Assert.False(tomorrow.IsClaimed);
        Assert.Equal(0, tomorrow.Progress);
        Assert.Equal(StreakStateAtRisk(), (await db.Get<IHeroService>().GetHeroAsync(Ct)).Streak.State);
    }

    private static CodeQuest.Core.Progression.StreakState StreakStateAtRisk() => CodeQuest.Core.Progression.StreakState.AtRisk;

    [Fact]
    public async Task Bosses_unlock_after_enough_lessons_and_drop_loot_on_victory()
    {
        await using var db = await NewHeroAsync(HeroClass.CodeMage);
        var game = db.Get<IGameService>();

        Assert.Null(await game.StartBattleAsync("indentation-hydra", Ct));
        await ClearAsync(db, "python", 4);

        var battle = await game.StartBattleAsync("indentation-hydra", Ct);
        Assert.NotNull(battle);
        Assert.Equal(BossStatus.Ready, battle.Boss.Status);
        Assert.Equal(battle.Boss.Hp + 2, battle.Questions.Count);

        var answers = new List<BattleAnswer>();
        foreach (var question in battle.Questions.Take(battle.Boss.Hp))
        {
            var check = await game.CheckAnswerAsync(question.Id, 0, Ct);
            answers.Add(new BattleAnswer(question.Id, check.CorrectIndex));
        }

        var outcome = await game.FinishBattleAsync("indentation-hydra", answers, Ct);

        Assert.Equal(BattleResult.Victory, outcome.Result);
        Assert.Equal(3, outcome.HeartsLeft);
        Assert.Contains(outcome.Outcome.Events, e => e is RewardGained { Xp: 220 }); // +10% for a Code Mage
        Assert.Contains(outcome.Outcome.Events, e => e is LootDropped { Name: "Hydra Tamer" });
        Assert.Contains(outcome.Outcome.Events, e => e is AchievementUnlocked { Name: "Giant Slayer" });

        var bosses = await game.GetBossesAsync(Ct);
        Assert.Equal(BossStatus.Defeated, bosses.Single(b => b.Slug == "indentation-hydra").Status);
        Assert.True((await game.GetQuestBoardAsync(Ct)).Single(q => q.Title == "Hydra hunt").CanClaim);
        Assert.True((await db.Get<IHeroService>().GetArmoryAsync(Ct)).Single(i => i.Slug == "hydra-tamer").Owned);
    }

    [Fact]
    public async Task Battles_are_regraded_on_the_server()
    {
        await using var db = await NewHeroAsync();
        var game = db.Get<IGameService>();
        await ClearAsync(db, "python", 4);
        var battle = await game.StartBattleAsync("indentation-hydra", Ct);

        // Claiming victory with wrong answers doesn't work.
        var wrong = new List<BattleAnswer>();
        foreach (var question in battle!.Questions)
        {
            var check = await game.CheckAnswerAsync(question.Id, 0, Ct);
            wrong.Add(new BattleAnswer(question.Id, (check.CorrectIndex + 1) % 4));
        }

        var outcome = await game.FinishBattleAsync("indentation-hydra", wrong, Ct);
        Assert.Equal(BattleResult.Defeat, outcome.Result);
        Assert.Empty(outcome.Outcome.Events);

        // Neither do questions from another region.
        var (csharpId, csharpCorrect) = await LessonAsync(db, "csharp", "hello-csharp");
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var csharpQuestion = await context.Questions.SingleAsync(q => q.LessonId == csharpId, Ct);
        var foreign = Enumerable.Repeat(new BattleAnswer(csharpQuestion.Id, csharpCorrect), 6).ToList();
        Assert.NotEqual(BattleResult.Victory, (await game.FinishBattleAsync("indentation-hydra", foreign, Ct)).Result);
    }

    [Fact]
    public async Task Shop_needs_enough_gold_and_items_can_be_equipped()
    {
        await using var db = await NewHeroAsync();
        var heroes = db.Get<IHeroService>();
        var curious = (await heroes.GetArmoryAsync(Ct)).Single(i => i.Slug == "the-curious");
        var bossLoot = (await heroes.GetArmoryAsync(Ct)).Single(i => i.Slug == "null-slayer");

        Assert.False((await heroes.BuyItemAsync(curious.Id, Ct)).Success); // 0 gold
        Assert.False((await heroes.BuyItemAsync(bossLoot.Id, Ct)).Success); // not for sale
        Assert.False((await heroes.EquipItemAsync(curious.Id, Ct)).Success); // not owned

        await ClearAsync(db, "python", 3); // earns well over 50 gold
        var bought = await heroes.BuyItemAsync(curious.Id, Ct);
        Assert.True(bought.Success);
        Assert.False((await heroes.BuyItemAsync(curious.Id, Ct)).Success); // already owned

        Assert.True((await heroes.EquipItemAsync(curious.Id, Ct)).Success);
        Assert.Equal("the Curious", (await heroes.GetHeroAsync(Ct)).Title);

        Assert.True((await heroes.UnequipAsync(ItemKind.Title, Ct)).Success);
        Assert.Null((await heroes.GetHeroAsync(Ct)).Title);
    }

    [Fact]
    public async Task Gold_and_xp_always_match_the_ledger()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, new FixedTimeProvider(new DateTimeOffset(2026, 11, 28, 15, 0, 0, TimeSpan.Zero)));
        await ClearAsync(db, "csharp", 6); // finishes the track and earns more achievements

        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var learner = await context.Learners.SingleAsync(Ct);
        Assert.Equal(await context.Rewards.SumAsync(r => r.Xp, Ct), learner.TotalXp);
        Assert.Equal(await context.Rewards.SumAsync(r => r.Gold, Ct), learner.Gold);
    }

    [Fact]
    public async Task Reset_clears_progress_but_keeps_the_hero()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, new FixedTimeProvider(new DateTimeOffset(2026, 11, 28, 15, 0, 0, TimeSpan.Zero)));
        var heroes = db.Get<IHeroService>();

        Assert.True((await heroes.ResetProgressAsync(Ct)).Success);

        var sheet = await heroes.GetCharacterAsync(Ct);
        Assert.Equal(HeroClass.CodeMage, sheet.Hero.Class);
        Assert.Equal(0, sheet.Hero.TotalXp);
        Assert.Equal(0, sheet.Hero.Gold);
        Assert.Null(sheet.Hero.Title);
        Assert.Equal(0, sheet.Stats.LessonsCompleted);
        Assert.Equal(0, sheet.AchievementsUnlocked);
    }

    [Fact]
    public async Task Leaving_a_trial_and_coming_back_keeps_the_misses()
    {
        await using var db = await NewHeroAsync(HeroClass.SharpKnight);
        var game = db.Get<IGameService>();
        var (id, correct) = await LessonAsync(db, "python", "hello-python");

        await game.AnswerLessonAsync(id, (correct + 1) % 4, 0, Ct);
        await game.AnswerLessonAsync(id, (correct + 2) % 4, 1, Ct);
        Assert.Equal(2, (await game.GetLessonTrialAsync("python", "hello-python", Ct))!.Misses);

        // A reloaded page starts counting from 0 again, but the answer has already been shown.
        var cleared = await game.AnswerLessonAsync(id, correct, 0, Ct);

        Assert.Equal(25, Assert.IsType<RewardGained>(cleared.Outcome.Events[0]).Xp);
        Assert.Equal(0, (await game.GetLessonTrialAsync("python", "hello-python", Ct))!.Misses);
    }

    [Fact]
    public async Task Corrected_questions_reach_existing_databases()
    {
        await using var db = await NewHeroAsync(HeroClass.CodeMage);
        var (id, correct) = await LessonAsync(db, "python", "hello-python");
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        await context.Questions.Where(q => q.LessonId == id).ExecuteUpdateAsync(s => s.SetProperty(q => q.Prompt, "Old").SetProperty(q => q.CorrectIndex, 99), Ct);
        var questions = await context.Questions.CountAsync(Ct);

        await context.Database.MigrateAsync(Ct); // what the app does on every start

        Assert.Equal((id, correct), await LessonAsync(db, "python", "hello-python"));
        Assert.Equal(questions, await context.Questions.CountAsync(Ct));
    }
}
