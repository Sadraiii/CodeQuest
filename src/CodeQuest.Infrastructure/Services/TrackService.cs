using CodeQuest.Core.Entities;
using CodeQuest.Core.Tracks;
using CodeQuest.Infrastructure.Data;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class TrackService(IDbContextFactory<CodeQuestDbContext> dbFactory, TimeProvider time) : ITrackService
{
    public async Task<IReadOnlyList<TrackDetail>> GetTracksAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);

        var tracks = await db.Tracks.AsNoTracking()
            .Include(t => t.Lessons)
            .OrderBy(t => t.SortOrder)
            .ToListAsync(cancellationToken);
        var learnerId = await db.Learners.OrderBy(l => l.Id).Select(l => l.Id).FirstAsync(cancellationToken);
        var completions = await db.LessonCompletions.AsNoTracking()
            .Where(c => c.LearnerId == learnerId)
            .ToListAsync(cancellationToken);

        var saved = (await db.SavedLessons.AsNoTracking()
            .Where(s => s.LearnerId == learnerId)
            .Select(s => new { s.TrackSlug, s.LessonSlug })
            .ToListAsync(cancellationToken)).Select(s => (s.TrackSlug, s.LessonSlug)).ToHashSet();

        var starts = await Placements.StartOrdersAsync(db, learnerId, cancellationToken);
        var lessonsById = tracks.SelectMany(t => t.Lessons).ToDictionary(l => l.Id);
        var completedIds = completions.Select(c => c.LessonId).ToHashSet();

        return tracks.Select(track =>
        {
            var ordered = track.Lessons.OrderBy(l => l.Order).ToList();
            var start = starts.GetValueOrDefault(track.Id);
            var nextId = DashboardService.NextIn(ordered, completedIds, start)?.Id;
            var lessons = ordered
                .Select(l => new LessonStatusView(DashboardService.ToLessonView(l, track), completedIds.Contains(l.Id), l.Id == nextId, saved.Contains((track.Slug, l.Slug)),
                    l.Order < start && !completedIds.Contains(l.Id)))
                .ToList();
            return new TrackDetail(DashboardService.ToProgressView(track, completions, lessonsById), T(track.Description), lessons);
        }).ToList();
    }

    public async Task<bool> IsSavedAsync(string trackSlug, string lessonSlug, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        return await db.SavedLessons.AnyAsync(s => s.LearnerId == learner.Id && s.TrackSlug == trackSlug && s.LessonSlug == lessonSlug, cancellationToken);
    }

    public async Task SetSavedAsync(string trackSlug, string lessonSlug, bool saved, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        if (!await db.Lessons.AnyAsync(l => l.Track!.Slug == trackSlug && l.Slug == lessonSlug, cancellationToken))
        {
            throw new KeyNotFoundException($"Lesson {trackSlug}/{lessonSlug} does not exist.");
        }

        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var row = await db.SavedLessons.SingleOrDefaultAsync(
            s => s.LearnerId == learner.Id && s.TrackSlug == trackSlug && s.LessonSlug == lessonSlug, cancellationToken);
        if (saved == row is not null) { return; }

        if (row is null)
        {
            db.SavedLessons.Add(new SavedLesson { LearnerId = learner.Id, TrackSlug = trackSlug, LessonSlug = lessonSlug, SavedAtUtc = time.GetUtcNow().UtcDateTime });
        }
        else
        {
            db.SavedLessons.Remove(row);
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
