using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Progression;
using CodeQuest.Core.Tracks;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;

namespace CodeQuest.Tests.Infrastructure;

public class DashboardServiceTests
{
    private static readonly FixedTimeProvider Clock = new(new DateTimeOffset(2026, 11, 28, 15, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task New_learner_starts_from_zero()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, Clock);

        var snapshot = await db.Get<IDashboardService>().GetSnapshotAsync(TestContext.Current.CancellationToken);

        Assert.False(snapshot.Hero.IsCreated);
        Assert.Equal(0, snapshot.Hero.TotalXp);
        Assert.Equal(1, snapshot.Hero.Level.Level);
        Assert.Equal(StreakState.None, snapshot.Hero.Streak.State);
        Assert.Equal(0, snapshot.LessonsCompleted);
        Assert.Empty(snapshot.RecentLessons);
        Assert.All(snapshot.DailyQuests, q => Assert.Equal(0, q.Progress));
        Assert.Equal(11, snapshot.Tracks.Count);
        Assert.All(snapshot.Tracks, t => Assert.Equal(0, t.LessonsCompleted));

        // With nothing done yet, the first lesson of the first track is recommended.
        Assert.NotNull(snapshot.RecommendedNext);
        Assert.Equal("python", snapshot.RecommendedNext.TrackSlug);
        Assert.Equal(1, snapshot.RecommendedNext.Order);
    }

    [Theory]
    [InlineData(CodeQuest.Core.Entities.HeroClass.CodeMage, "indentation-hydra")]
    [InlineData(CodeQuest.Core.Entities.HeroClass.SharpKnight, "null-reference-wraith")]
    public async Task New_hero_meets_the_boss_of_their_own_region(CodeQuest.Core.Entities.HeroClass heroClass, string boss)
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, Clock);
        await db.Get<CodeQuest.Core.Game.IHeroService>().CreateHeroAsync("Robin", heroClass, TestContext.Current.CancellationToken);

        var snapshot = await db.Get<IDashboardService>().GetSnapshotAsync(TestContext.Current.CancellationToken);

        Assert.Equal(boss, snapshot.NextBoss?.Slug);
        Assert.Equal(snapshot.RecommendedNext?.TrackSlug, snapshot.NextBoss?.TrackSlug);
    }

    [Fact]
    public async Task Demo_progress_drives_every_dashboard_section()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, Clock);

        var snapshot = await db.Get<IDashboardService>().GetSnapshotAsync(TestContext.Current.CancellationToken);

        Assert.Equal(13, snapshot.LessonsCompleted);
        Assert.Equal(CodeQuest.Core.Entities.HeroClass.CodeMage, snapshot.Hero.Class);
        Assert.Equal(LevelCalculator.FromTotalXp(snapshot.Hero.TotalXp), snapshot.Hero.Level);
        Assert.Equal("Hydra Tamer", snapshot.Hero.Title);
        Assert.Equal("arcane", snapshot.Hero.Frame);
        Assert.True(snapshot.Hero.Gold > 0);
        Assert.Equal(StreakState.Safe, snapshot.Hero.Streak.State);
        Assert.Equal(7, snapshot.Hero.Streak.Days);

        Assert.Equal("python", snapshot.CurrentPath?.Slug);
        Assert.Equal(7, snapshot.CurrentPath?.LessonsCompleted);
        Assert.Equal("Dictionaries & Sets", snapshot.RecommendedNext?.Title);

        Assert.Equal(5, snapshot.RecentLessons.Count);
        Assert.Equal("Lists & Tuples", snapshot.RecentLessons[0].Title);
        Assert.True(snapshot.RecentLessons.Zip(snapshot.RecentLessons.Skip(1)).All(p => p.First.CompletedAtUtc >= p.Second.CompletedAtUtc));

        Assert.True(snapshot.XpEarnedToday >= 50);
        var warmUp = snapshot.DailyQuests.Single(q => q.Title == "Warm-up");
        Assert.True(warmUp.CanClaim);

        // The Hydra is beaten, so the dashboard points at the next boss that's ready: the C# Wraith.
        Assert.Equal("null-reference-wraith", snapshot.NextBoss?.Slug);
        Assert.Equal(CodeQuest.Core.Dashboard.BossStatus.Ready, snapshot.NextBoss?.Status);
    }

    [Fact]
    public async Task Track_service_marks_done_next_and_locked_lessons()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, Clock);

        var tracks = await db.Get<ITrackService>().GetTracksAsync(TestContext.Current.CancellationToken);
        var python = tracks.Single(t => t.Progress.Slug == "python");

        Assert.Equal(7, python.Lessons.Count(l => l.IsCompleted));
        var next = Assert.Single(python.Lessons, l => l.IsNext);
        Assert.Equal(8, next.Lesson.Order);
        Assert.Equal(Enumerable.Range(1, python.Lessons.Count), python.Lessons.Select(l => l.Lesson.Order));

        var blazor = tracks.Single(t => t.Progress.Slug == "blazor");
        Assert.Equal(1, blazor.Lessons.Single(l => l.IsNext).Lesson.Order);
    }

    [Fact]
    public async Task Seeding_adds_a_new_track_to_an_existing_database()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, Clock);
        var factory = db.Get<Microsoft.EntityFrameworkCore.IDbContextFactory<CodeQuest.Infrastructure.Data.CodeQuestDbContext>>();

        // Take the database back to before the cybersecurity track existed.
        await using (var context = await factory.CreateDbContextAsync(ct))
        {
            context.Bosses.Remove(context.Bosses.Single(b => b.Slug == "the-phantom-packet"));
            context.Items.Remove(context.Items.Single(i => i.Slug == "gate-warden"));
            context.Quests.RemoveRange(context.Quests.Where(q => q.TrackId == 5));
            context.Tracks.Remove(context.Tracks.Single(t => t.Slug == "cybersecurity"));
            await context.SaveChangesAsync(ct);
            await Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.MigrateAsync(context.Database, ct);
        }

        await using var check = await factory.CreateDbContextAsync(ct);
        var track = check.Tracks.Single(t => t.Slug == "cybersecurity");
        Assert.Equal(18, check.Lessons.Count(l => l.TrackId == track.Id));
        Assert.Equal(158, check.Questions.Count());
        Assert.Equal(track.Id, check.Bosses.Single(b => b.Slug == "the-phantom-packet").TrackId);
        Assert.Equal(1, check.Items.Count(i => i.Slug == "gate-warden"));
        Assert.Equal(2, check.Quests.Count(q => q.TrackId == track.Id));
        Assert.Equal(13, check.LessonCompletions.Count());
    }

    [Fact]
    public async Task Seeding_is_idempotent()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, Clock);
        var factory = db.Get<Microsoft.EntityFrameworkCore.IDbContextFactory<CodeQuest.Infrastructure.Data.CodeQuestDbContext>>();

        await using (var context = await factory.CreateDbContextAsync(TestContext.Current.CancellationToken))
        {
            // Migrating again re-runs the seeding hook; it must not duplicate anything.
            await Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.MigrateAsync(context.Database, TestContext.Current.CancellationToken);
        }

        await using var check = await factory.CreateDbContextAsync(TestContext.Current.CancellationToken);
        Assert.Equal(11, check.Tracks.Count());
        Assert.Equal(158, check.Questions.Count());
        Assert.Equal(GameContentSeed.CreateBosses().Count, check.Bosses.Count());
        Assert.Equal(1, check.Learners.Count());
        Assert.Equal(13, check.LessonCompletions.Count());
    }

    [Theory]
    [InlineData("algorithms", "brute-force-minotaur", "shortcut-finder", "wind-the-clockwork", "face-the-minotaur")]
    [InlineData("networking", "packet-kraken", "signal-keeper", "light-the-beacon", "untangle-the-kraken")]
    public async Task An_older_save_gets_a_new_region_and_keeps_its_progress(
        string region, string bossSlug, string lootSlug, string mainQuest, string bossQuest)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, Clock);
        var factory = db.Get<Microsoft.EntityFrameworkCore.IDbContextFactory<CodeQuest.Infrastructure.Data.CodeQuestDbContext>>();

        (int Xp, int Gold, int Lessons, int Achievements, int Rewards) before;
        await using (var context = await factory.CreateDbContextAsync(ct))
        {
            context.Bosses.Remove(context.Bosses.Single(b => b.Slug == bossSlug));
            context.Items.Remove(context.Items.Single(i => i.Slug == lootSlug));
            context.Quests.RemoveRange(context.Quests.Where(q => q.Slug == mainQuest || q.Slug == bossQuest));
            context.Tracks.Remove(context.Tracks.Single(t => t.Slug == region));
            await context.SaveChangesAsync(ct);
            var learner = context.Learners.Single();
            before = (learner.TotalXp, learner.Gold, context.LessonCompletions.Count(), context.LearnerAchievements.Count(), context.Rewards.Count());
            await Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.MigrateAsync(context.Database, ct);
        }

        await using var check = await factory.CreateDbContextAsync(ct);
        var track = check.Tracks.Single(t => t.Slug == region);
        Assert.Equal(13, check.Lessons.Count(l => l.TrackId == track.Id));
        Assert.Equal(track.Id, check.Bosses.Single(b => b.Slug == bossSlug).TrackId);
        Assert.Equal(2, check.Quests.Count(q => q.TrackId == track.Id));
        var after = check.Learners.Single();
        Assert.Equal(before, (after.TotalXp, after.Gold, check.LessonCompletions.Count(), check.LearnerAchievements.Count(), check.Rewards.Count()));
    }

    [Fact]
    public async Task An_older_save_gets_the_cloud_harbour_region_and_keeps_its_progress()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, Clock);
        var factory = db.Get<Microsoft.EntityFrameworkCore.IDbContextFactory<CodeQuest.Infrastructure.Data.CodeQuestDbContext>>();

        (int Xp, int Gold, int Lessons, int Achievements, int Rewards) before;
        await using (var context = await factory.CreateDbContextAsync(ct))
        {
            context.Bosses.Remove(context.Bosses.Single(b => b.Slug == "merge-conflict-crab"));
            context.Items.Remove(context.Items.Single(i => i.Slug == "peacemaker"));
            context.Quests.RemoveRange(context.Quests.Where(q => q.Slug == "dock-at-cloud-harbour" || q.Slug == "untangle-the-crab"));
            context.Tracks.Remove(context.Tracks.Single(t => t.Slug == "git-docker-cloud"));
            await context.SaveChangesAsync(ct);
            var learner = context.Learners.Single();
            before = (learner.TotalXp, learner.Gold, context.LessonCompletions.Count(), context.LearnerAchievements.Count(), context.Rewards.Count());
            await Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.MigrateAsync(context.Database, ct);
        }

        await using var check = await factory.CreateDbContextAsync(ct);
        var track = check.Tracks.Single(t => t.Slug == "git-docker-cloud");
        Assert.Equal(13, check.Lessons.Count(l => l.TrackId == track.Id));
        Assert.Equal(track.Id, check.Bosses.Single(b => b.Slug == "merge-conflict-crab").TrackId);
        Assert.Equal(2, check.Quests.Count(q => q.TrackId == track.Id));
        var after = check.Learners.Single();
        Assert.Equal(before, (after.TotalXp, after.Gold, check.LessonCompletions.Count(), check.LearnerAchievements.Count(), check.Rewards.Count()));
    }

    [Fact]
    public async Task An_older_save_gets_the_architecture_region_and_keeps_its_progress()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, Clock);
        var factory = db.Get<Microsoft.EntityFrameworkCore.IDbContextFactory<CodeQuest.Infrastructure.Data.CodeQuestDbContext>>();

        (int Xp, int Gold, int Lessons, int Achievements, int Rewards) before;
        await using (var context = await factory.CreateDbContextAsync(ct))
        {
            context.Bosses.Remove(context.Bosses.Single(b => b.Slug == "big-ball-of-mud"));
            context.Items.Remove(context.Items.Single(i => i.Slug == "mason-of-boundaries"));
            context.Quests.RemoveRange(context.Quests.Where(q => q.Slug == "raise-the-halls" || q.Slug == "unmake-the-mud"));
            context.Tracks.Remove(context.Tracks.Single(t => t.Slug == "architecture"));
            await context.SaveChangesAsync(ct);
            var learner = context.Learners.Single();
            before = (learner.TotalXp, learner.Gold, context.LessonCompletions.Count(), context.LearnerAchievements.Count(), context.Rewards.Count());
            await Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.MigrateAsync(context.Database, ct);
        }

        await using var check = await factory.CreateDbContextAsync(ct);
        var track = check.Tracks.Single(t => t.Slug == "architecture");
        Assert.Equal(13, check.Lessons.Count(l => l.TrackId == track.Id));
        Assert.Equal(track.Id, check.Bosses.Single(b => b.Slug == "big-ball-of-mud").TrackId);
        Assert.Equal(2, check.Quests.Count(q => q.TrackId == track.Id));
        var after = check.Learners.Single();
        Assert.Equal(before, (after.TotalXp, after.Gold, check.LessonCompletions.Count(), check.LearnerAchievements.Count(), check.Rewards.Count()));
    }

    [Fact]
    public async Task An_older_save_gets_the_SQL_region_and_keeps_its_progress()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, Clock);
        var factory = db.Get<Microsoft.EntityFrameworkCore.IDbContextFactory<CodeQuest.Infrastructure.Data.CodeQuestDbContext>>();

        (int Xp, int Gold, int Lessons, int Achievements, int Rewards) before;
        await using (var context = await factory.CreateDbContextAsync(ct))
        {
            context.Bosses.Remove(context.Bosses.Single(b => b.Slug == "cartesian-colossus"));
            context.Items.Remove(context.Items.Single(i => i.Slug == "row-tamer"));
            context.Quests.RemoveRange(context.Quests.Where(q => q.Slug == "open-the-ledgers" || q.Slug == "fell-the-colossus"));
            context.Tracks.Remove(context.Tracks.Single(t => t.Slug == "sql"));
            await context.SaveChangesAsync(ct);
            var learner = context.Learners.Single();
            before = (learner.TotalXp, learner.Gold, context.LessonCompletions.Count(), context.LearnerAchievements.Count(), context.Rewards.Count());
            await Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions.MigrateAsync(context.Database, ct);
        }

        await using var check = await factory.CreateDbContextAsync(ct);
        var track = check.Tracks.Single(t => t.Slug == "sql");
        Assert.Equal(13, check.Lessons.Count(l => l.TrackId == track.Id));
        Assert.Equal(track.Id, check.Bosses.Single(b => b.Slug == "cartesian-colossus").TrackId);
        Assert.Equal(2, check.Quests.Count(q => q.TrackId == track.Id));
        var after = check.Learners.Single();
        Assert.Equal(before, (after.TotalXp, after.Gold, check.LessonCompletions.Count(), check.LearnerAchievements.Count(), check.Rewards.Count()));
    }
}
