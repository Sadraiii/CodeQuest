using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Phone;
using CodeQuest.Core.Progression;
using CodeQuest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class PhoneStateService(
    IDbContextFactory<CodeQuestDbContext> dbFactory, IDashboardService dashboard) : IPhoneStateService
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
            [.. snapshot.DailyQuests.Select(q => new QuestProgress(q.Title, q.Progress, q.Target))]);
    }
}
