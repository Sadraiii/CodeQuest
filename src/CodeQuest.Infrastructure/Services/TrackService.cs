using CodeQuest.Core.Tracks;
using CodeQuest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class TrackService(IDbContextFactory<CodeQuestDbContext> dbFactory) : ITrackService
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

        var lessonsById = tracks.SelectMany(t => t.Lessons).ToDictionary(l => l.Id);
        var completedIds = completions.Select(c => c.LessonId).ToHashSet();

        return tracks.Select(track =>
        {
            var ordered = track.Lessons.OrderBy(l => l.Order).ToList();
            var nextId = ordered.FirstOrDefault(l => !completedIds.Contains(l.Id))?.Id;
            var lessons = ordered
                .Select(l => new LessonStatusView(DashboardService.ToLessonView(l, track), completedIds.Contains(l.Id), l.Id == nextId))
                .ToList();
            return new TrackDetail(DashboardService.ToProgressView(track, completions, lessonsById), track.Description, lessons);
        }).ToList();
    }

    public async Task<IReadOnlyList<QuestView>> GetQuestsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.Quests.AsNoTracking()
            .OrderBy(q => q.Kind).ThenBy(q => q.Id)
            .Select(q => new QuestView(q.Id, q.Title, q.Description, q.Kind, q.Icon, q.XpReward, q.Target, q.Track != null ? q.Track.Name : null))
            .ToListAsync(cancellationToken);
    }
}
