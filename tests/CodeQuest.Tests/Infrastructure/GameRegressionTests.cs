using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Progression;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Infrastructure.Services;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

/// <summary>Bugs found by playing the game, kept from coming back.</summary>
public class GameRegressionTests
{
    // A Wednesday.
    private static readonly DateTimeOffset Start = new(2026, 12, 2, 15, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<TestDatabase> NewHeroAsync(FixedTimeProvider clock)
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, clock);
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        return db;
    }

    private static async Task ClearLessonAsync(TestDatabase db, int order)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var lesson = await context.Lessons.Include(l => l.Question).SingleAsync(l => l.Track!.Slug == "python" && l.Order == order, Ct);
        Assert.True((await db.Get<IGameService>().AnswerLessonAsync(lesson.Id, lesson.Question!.CorrectIndex, 0, Ct)).LessonCleared);
    }

    private static async Task<QuestStatusView> WeekWarriorAsync(TestDatabase db) =>
        (await db.Get<IGameService>().GetQuestBoardAsync(Ct)).Single(q => q.Title == "Week warrior");

    [Fact]
    public async Task A_finished_streak_quest_can_still_be_claimed_after_the_streak_lapses()
    {
        var clock = new FixedTimeProvider(Start);
        await using var db = await NewHeroAsync(clock);
        for (var day = 1; day <= 7; day++)
        {
            clock.Now = Start.AddDays(day);
            await ClearLessonAsync(db, day);
        }

        clock.Now = Start.AddDays(12);
        Assert.Equal(StreakState.None, (await db.Get<IHeroService>().GetHeroAsync(Ct)).Streak.State);

        var quest = await WeekWarriorAsync(db);
        Assert.True(quest.CanClaim);
        Assert.True((await db.Get<IGameService>().ClaimQuestAsync(quest.Id, Ct)).Success);
    }

    [Fact]
    public async Task An_unfinished_streak_quest_shows_the_current_streak()
    {
        var clock = new FixedTimeProvider(Start);
        await using var db = await NewHeroAsync(clock);
        await ClearLessonAsync(db, 1);
        clock.Now = Start.AddDays(1);
        await ClearLessonAsync(db, 2);
        Assert.Equal(2, (await WeekWarriorAsync(db)).Progress);

        clock.Now = Start.AddDays(5);
        Assert.Equal(0, (await WeekWarriorAsync(db)).Progress);
    }

    [Fact]
    public async Task Buying_a_freeze_does_not_revive_a_lapsed_streak()
    {
        var clock = new FixedTimeProvider(Start);
        await using var db = await NewHeroAsync(clock);
        await ClearLessonAsync(db, 1);
        clock.Now = Start.AddDays(1);
        await ClearLessonAsync(db, 2);
        await using (var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct))
        {
            await context.Learners.ExecuteUpdateAsync(s => s.SetProperty(l => l.Gems, 6), Ct);
        }

        clock.Now = Start.AddDays(3); // one day missed, with no freeze held
        Assert.True((await db.Get<IGameService>().BuyStreakFreezeAsync(Ct)).Success);

        var hero = await db.Get<IHeroService>().GetHeroAsync(Ct);
        Assert.Equal(0, hero.Streak.Days);
        Assert.Equal(1, hero.StreakFreezes);

        await ClearLessonAsync(db, 3);
        hero = await db.Get<IHeroService>().GetHeroAsync(Ct);
        Assert.Equal(1, hero.Streak.Days);
        Assert.Equal(1, hero.StreakFreezes); // kept for a real save
    }

    [Fact]
    public async Task A_beaten_boss_shows_what_a_rematch_really_pays()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, new FixedTimeProvider(Start));
        var hydra = (await db.Get<IGameService>().GetBossesAsync(Ct)).Single(b => b.Slug == "indentation-hydra");
        var wraith = (await db.Get<IGameService>().GetBossesAsync(Ct)).Single(b => b.Slug == "null-reference-wraith");

        Assert.Equal((50, 25), (hydra.NextXpReward, hydra.NextGoldReward));
        Assert.Equal((200, 100), (wraith.NextXpReward, wraith.NextGoldReward));
    }

    [Theory]
    [InlineData("2027-03-28T10:00:00Z", "2027-03-27T23:00:00Z")] // clocks go forward
    [InlineData("2026-10-25T10:00:00Z", "2026-10-24T22:00:00Z")] // clocks go back
    [InlineData("2026-12-02T10:00:00Z", "2026-12-01T23:00:00Z")]
    public void The_day_starts_at_local_midnight_even_when_the_clocks_change(string now, string midnight)
    {
        var clock = new CopenhagenClock(DateTimeOffset.Parse(now, System.Globalization.CultureInfo.InvariantCulture));

        Assert.Equal(DateTimeOffset.Parse(midnight, System.Globalization.CultureInfo.InvariantCulture).UtcDateTime, LearnerClock.StartOfTodayUtc(clock));
    }

    private sealed class CopenhagenClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
        public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");
    }
}
