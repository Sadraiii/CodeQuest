using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Progression;
using CodeQuest.Core.Tracks;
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

        Assert.Equal(0, snapshot.TotalXp);
        Assert.Equal(1, snapshot.Level.Level);
        Assert.Equal(StreakState.None, snapshot.Streak.State);
        Assert.Equal(0, snapshot.LessonsCompleted);
        Assert.Empty(snapshot.RecentLessons);
        Assert.All(snapshot.DailyQuests, q => Assert.Equal(0, q.Progress));
        Assert.Equal(4, snapshot.Tracks.Count);
        Assert.All(snapshot.Tracks, t => Assert.Equal(0, t.LessonsCompleted));

        // With nothing done yet, the first lesson of the first track is recommended.
        Assert.NotNull(snapshot.RecommendedNext);
        Assert.Equal("python", snapshot.RecommendedNext.TrackSlug);
        Assert.Equal(1, snapshot.RecommendedNext.Order);
    }

    [Fact]
    public async Task Demo_progress_drives_every_dashboard_section()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, Clock);

        var snapshot = await db.Get<IDashboardService>().GetSnapshotAsync(TestContext.Current.CancellationToken);

        Assert.Equal(13, snapshot.LessonsCompleted);
        Assert.Equal(650, snapshot.TotalXp);
        Assert.Equal(LevelCalculator.FromTotalXp(650), snapshot.Level);
        Assert.Equal(StreakState.Safe, snapshot.Streak.State);
        Assert.Equal(7, snapshot.Streak.Days);

        Assert.Equal("python", snapshot.CurrentPath?.Slug);
        Assert.Equal(7, snapshot.CurrentPath?.LessonsCompleted);
        Assert.Equal("Dictionaries & Sets", snapshot.RecommendedNext?.Title);

        Assert.Equal(5, snapshot.RecentLessons.Count);
        Assert.Equal("Lists & Tuples", snapshot.RecentLessons[0].Title);
        Assert.True(snapshot.RecentLessons.Zip(snapshot.RecentLessons.Skip(1)).All(p => p.First.CompletedAtUtc >= p.Second.CompletedAtUtc));

        Assert.True(snapshot.XpEarnedToday >= 50);
        Assert.True(snapshot.DailyQuests.Single(q => q.Title == "Warm-up").IsComplete);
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
        Assert.Equal(4, check.Tracks.Count());
        Assert.Equal(1, check.Learners.Count());
        Assert.Equal(13, check.LessonCompletions.Count());
    }
}
