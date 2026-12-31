using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public class RecordsTests
{
    // A Wednesday: the league week started on Monday 30 November.
    private static readonly DateTimeOffset Wednesday = new(2026, 12, 2, 15, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<TestDatabase> NewHeroAsync(FixedTimeProvider clock)
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, clock);
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        return db;
    }

    private static async Task ClearAsync(TestDatabase db, string track, int count)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        var lessons = await context.Lessons.Include(l => l.Question).Where(l => l.Track!.Slug == track).OrderBy(l => l.Order).Take(count).ToListAsync(Ct);
        foreach (var lesson in lessons)
        {
            Assert.True((await db.Get<IGameService>().AnswerLessonAsync(lesson.Id, lesson.Question!.CorrectIndex, 0, Ct)).Correct);
        }
    }

    [Theory]
    [InlineData(0, LeagueTier.Bronze)]
    [InlineData(149, LeagueTier.Bronze)]
    [InlineData(150, LeagueTier.Silver)]
    [InlineData(800, LeagueTier.Sapphire)]
    [InlineData(5000, LeagueTier.Diamond)]
    public void Weekly_xp_sets_the_tier(int xp, LeagueTier tier) => Assert.Equal(tier, LeagueRules.TierFor(xp));

    [Fact]
    public void Weeks_start_on_monday()
    {
        Assert.Equal(new DateOnly(2026, 11, 30), LeagueRules.WeekStart(new DateOnly(2026, 12, 2)));
        Assert.Equal(new DateOnly(2026, 11, 30), LeagueRules.WeekStart(new DateOnly(2026, 12, 6)));
        Assert.Equal(new DateOnly(2026, 11, 30), LeagueRules.WeekStart(new DateOnly(2026, 11, 30)));
        Assert.Null(LeagueRules.NextThreshold(1500));
    }

    [Fact]
    public async Task The_league_races_this_week_against_ghosts_of_past_weeks()
    {
        var clock = new FixedTimeProvider(Wednesday.AddDays(-7));
        await using var db = await NewHeroAsync(clock);
        await ClearAsync(db, "python", 3); // last week

        var first = await db.Get<IRecordsService>().GetLeagueAsync(Ct);
        Assert.Single(first.Table); // no past weeks yet

        clock.Now = Wednesday;
        await ClearAsync(db, "python", 4); // only the 4th lesson pays this week
        var league = await db.Get<IRecordsService>().GetLeagueAsync(Ct);

        Assert.Equal(LeagueRules.WeeksShown, league.Weeks.Count);
        Assert.Equal(new DateOnly(2026, 11, 30), league.Weeks[^1].Start);
        Assert.Equal(league.ThisWeekXp, league.Weeks[^1].Xp);
        Assert.True(league.Weeks[^2].Xp > league.ThisWeekXp);
        Assert.Equal(5, league.DaysLeft);
        // Last week is also the best week, and four weeks haven't passed yet, so there's one ghost.
        Assert.Equal(2, league.Table.Count);
        Assert.Contains(league.Table, e => e is { Name: "Last week's you", IsYou: false } && e.Xp == league.Weeks[^2].Xp);
        Assert.Equal(league.Table.OrderByDescending(e => e.Xp).Select(e => e.Xp), league.Table.Select(e => e.Xp));
        Assert.True(league.Rank > 1);
    }

    [Fact]
    public async Task The_best_week_and_the_average_join_once_there_is_enough_history()
    {
        var clock = new FixedTimeProvider(Wednesday.AddDays(-28));
        await using var db = await NewHeroAsync(clock);
        await ClearAsync(db, "python", 3);

        clock.Now = Wednesday;
        var league = await db.Get<IRecordsService>().GetLeagueAsync(Ct);

        var best = league.Weeks[^5].Xp;
        Assert.Equal(["Your best week", "Your 4-week average", "Ada", "Last week's you"], league.Table.Select(e => e.Name));
        Assert.Equal([best, best / 4, 0, 0], league.Table.Select(e => e.Xp));
    }

    [Fact]
    public async Task A_certificate_needs_every_lesson_and_the_boss()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Wednesday));
        var records = db.Get<IRecordsService>();
        var game = db.Get<IGameService>();

        await ClearAsync(db, "python", 12);
        var python = (await records.GetCertificatesAsync(Ct)).Single(c => c.TrackSlug == "python");
        Assert.Equal(12, python.LessonsCleared);
        Assert.False(python.Earned); // the boss still stands

        var battle = (await game.StartBattleAsync("indentation-hydra", Ct))!;
        var answers = new List<BattleAnswer>();
        foreach (var question in battle.Questions.Take(battle.Boss.Hp))
        {
            answers.Add(new BattleAnswer(question.Id, (await game.CheckAnswerAsync(question.Id, 0, Ct)).CorrectIndex));
        }

        Assert.Equal(BattleResult.Victory, (await game.FinishBattleAsync("indentation-hydra", answers, Ct)).Result);

        var certificates = await records.GetCertificatesAsync(Ct);
        python = certificates.Single(c => c.TrackSlug == "python");
        Assert.True(python.Earned);
        Assert.Equal(new DateOnly(2026, 12, 2), python.EarnedOn);
        Assert.Equal("Ada", python.LearnerName);
        Assert.True(python.XpEarned > 0);
        Assert.DoesNotContain(certificates, c => c.TrackSlug != "python" && (c.Earned || c.CertificateId is not null));
    }

    private static async Task EarnPythonAsync(TestDatabase db)
    {
        await ClearAsync(db, "python", 12);
        await DefeatHydraAsync(db);
    }

    private static async Task<int> DefeatHydraAsync(TestDatabase db)
    {
        var game = db.Get<IGameService>();
        var battle = (await game.StartBattleAsync("indentation-hydra", Ct))!;
        var answers = new List<BattleAnswer>();
        foreach (var question in battle.Questions.Take(battle.Boss.Hp))
        {
            answers.Add(new BattleAnswer(question.Id, (await game.CheckAnswerAsync(question.Id, 0, Ct)).CorrectIndex));
        }

        var outcome = await game.FinishBattleAsync("indentation-hydra", answers, Ct);
        Assert.Equal(BattleResult.Victory, outcome.Result);
        return outcome.Outcome.Events.OfType<RewardGained>().Where(r => r.Reason.StartsWith("Defeated", StringComparison.Ordinal)).Sum(r => r.Xp);
    }

    private static async Task<CertificateView> PythonAsync(TestDatabase db) =>
        (await db.Get<IRecordsService>().GetCertificatesAsync(Ct)).Single(c => c.TrackSlug == "python");

    [Fact]
    public async Task An_earned_certificate_is_stored_and_does_not_change_when_its_region_grows()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Wednesday));
        await EarnPythonAsync(db);
        var earned = await PythonAsync(db);
        Assert.Matches("^CQ-[0-9A-F]{4}-[0-9A-F]{4}-[0-9A-F]{4}$", earned.CertificateId);

        await using (var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct))
        {
            var track = await context.Tracks.Include(t => t.Lessons).SingleAsync(t => t.Slug == "python", Ct);
            context.Lessons.Add(new Lesson { TrackId = track.Id, Slug = "added-later", Title = "Added later", Summary = "New.", Order = track.Lessons.Max(l => l.Order) + 1 });
            var learner = await context.Learners.SingleAsync(Ct);
            learner.DisplayName = "Grace";
            await context.SaveChangesAsync(Ct);
        }

        Assert.Equal(earned, await PythonAsync(db));
    }

    [Fact]
    public async Task A_reset_keeps_certificates_already_earned()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Wednesday));
        await EarnPythonAsync(db);
        var earned = await PythonAsync(db);

        Assert.True((await db.Get<IHeroService>().ResetProgressAsync(Ct)).Success);
        Assert.Equal(earned, await PythonAsync(db));

        // Earning the region again keeps the first certificate.
        await EarnPythonAsync(db);
        Assert.Equal(earned, await PythonAsync(db));
    }

    [Fact]
    public async Task A_boss_rematch_pays_once_a_day()
    {
        var clock = new FixedTimeProvider(Wednesday);
        await using var db = await NewHeroAsync(clock);
        await ClearAsync(db, "python", 4);

        Assert.True(await DefeatHydraAsync(db) > 0); // the first win
        Assert.True(await DefeatHydraAsync(db) > 0); // today's rematch
        var spent = await HydraAsync(db);
        Assert.True(spent.RematchPaidToday);
        Assert.Equal((0, 0), (spent.NextXpReward, spent.NextGoldReward));
        Assert.Equal(0, await DefeatHydraAsync(db));
        Assert.Equal(3, (await HydraAsync(db)).Victories);

        clock.Now = Wednesday.AddDays(1);
        Assert.False((await HydraAsync(db)).RematchPaidToday);
        Assert.True(await DefeatHydraAsync(db) > 0);
    }

    private static async Task<BossView> HydraAsync(TestDatabase db) =>
        (await db.Get<IGameService>().GetBossesAsync(Ct)).Single(b => b.Slug == "indentation-hydra");

    [Fact]
    public async Task Pathfinder_needs_the_regions_own_lessons_but_not_its_deeper_map()
    {
        await using var db = await NewHeroAsync(new FixedTimeProvider(Wednesday));

        await ClearAsync(db, "python", 11);
        Assert.False(await HasPathfinderAsync(db));

        await ClearAsync(db, "python", 12);
        Assert.True(await HasPathfinderAsync(db));
    }

    private static async Task<bool> HasPathfinderAsync(TestDatabase db)
    {
        await using var context = await db.Get<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync(Ct);
        return await context.LearnerAchievements.AnyAsync(a => a.Achievement!.Slug == "pathfinder", Ct);
    }
}
