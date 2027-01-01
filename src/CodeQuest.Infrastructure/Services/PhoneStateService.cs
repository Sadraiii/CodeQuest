using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Game;
using CodeQuest.Core.Phone;
using CodeQuest.Core.Progression;
using CodeQuest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class PhoneStateService(
    IDbContextFactory<CodeQuestDbContext> dbFactory, IDashboardService dashboard, TimeProvider time) : IPhoneStateService
{
    public async Task<PhoneState> GetAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await dashboard.GetSnapshotAsync(cancellationToken);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var cards = await db.ReviewCards.AsNoTracking()
            .Where(c => c.LearnerId == learner.Id)
            .Select(c => new CardDates(c.DueOn, c.LastReviewedOn))
            .ToListAsync(cancellationToken);

        var streak = snapshot.Hero.Streak;
        // Each freeze covers one missed day after the day following the last practice.
        DateOnly? ends = streak.State == StreakState.None ? null : learner.LastActiveOn?.AddDays(learner.StreakFreezes + 1);

        NextLesson? next = null;
        if (snapshot.RecommendedNext is { } lesson)
        {
            var track = snapshot.Tracks.Single(t => t.Slug == lesson.TrackSlug);
            next = new NextLesson(
                lesson.Title, track.Region, track.Slug, lesson.Order, track.LessonCount, $"/learn/{track.Slug}/{lesson.Slug}");
        }

        return new PhoneState(
            snapshot.Hero.IsCreated,
            streak.Days,
            ends,
            streak.State == StreakState.Safe,
            cards,
            next,
            [.. snapshot.DailyQuests.Select(q => new QuestProgress(q.Title, q.Progress, q.Target))],
            [.. snapshot.Tracks.Select(t => new RegionProgress(t.Slug, t.Region, t.LessonsCompleted, t.LessonCount))],
            await WeekAsync(db, learner.Id, cancellationToken));
    }

    /// <summary>This week against the one before, Monday to Sunday in local time, like the weekly league.</summary>
    private async Task<WeekStats> WeekAsync(CodeQuestDbContext db, int learnerId, CancellationToken cancellationToken)
    {
        var start = LeagueRules.WeekStart(LearnerClock.Today(time));
        var lastStart = start.AddDays(-7);
        // A day early, so no time zone can cut off the first Monday; the days are sorted out below.
        var since = lastStart.AddDays(-1).ToDateTime(TimeOnly.MinValue);

        var earned = await db.Rewards.AsNoTracking()
            .Where(r => r.LearnerId == learnerId && r.Xp > 0 && r.AtUtc >= since)
            .Select(r => new { r.AtUtc, r.Xp })
            .ToListAsync(cancellationToken);
        var completed = await db.LessonCompletions.AsNoTracking()
            .Where(c => c.LearnerId == learnerId && c.CompletedAtUtc >= since)
            .Select(c => c.CompletedAtUtc)
            .ToListAsync(cancellationToken);

        var byDay = earned.GroupBy(r => LocalDay(r.AtUtc)).ToDictionary(g => g.Key, g => g.Sum(r => r.Xp));
        return new WeekStats(
            start,
            [.. Enumerable.Range(0, 7).Select(i => byDay.GetValueOrDefault(start.AddDays(i)))],
            completed.Count(at => LocalDay(at) >= start),
            Enumerable.Range(0, 7).Sum(i => byDay.GetValueOrDefault(lastStart.AddDays(i))));
    }

    private DateOnly LocalDay(DateTime utc) => DateOnly.FromDateTime(
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), time.LocalTimeZone));
}
