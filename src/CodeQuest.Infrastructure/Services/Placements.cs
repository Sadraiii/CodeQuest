using CodeQuest.Core.Entities;
using CodeQuest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

internal static class Placements
{
    /// <summary>
    /// The order of the lesson the level check started the learner on, per track id. A track without one,
    /// or whose lesson no longer exists, is left out.
    /// </summary>
    public static async Task<Dictionary<int, int>> StartOrdersAsync(CodeQuestDbContext db, int learnerId, CancellationToken ct) =>
        await (from placement in db.Placements.AsNoTracking()
               where placement.LearnerId == learnerId
               from lesson in db.Lessons
               where lesson.Slug == placement.LessonSlug && lesson.Track!.Slug == placement.TrackSlug
               select new { lesson.TrackId, lesson.Order })
            .ToDictionaryAsync(x => x.TrackId, x => x.Order, ct);
}
