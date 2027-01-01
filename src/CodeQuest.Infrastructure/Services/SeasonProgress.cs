using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

/// <summary>
/// Seasonal goals, worked out from the ledger like the wardrobe's other unlocks, so there's nothing
/// to store, claim or lose.
/// </summary>
internal static class SeasonProgress
{
    public static async Task<IReadOnlyDictionary<(string Season, DateOnly Start), int>> LoadAsync(
        CodeQuestDbContext db, int learnerId, TimeProvider time, CancellationToken ct)
    {
        // Lessons, code tasks and reviews pay XP only for first-time work and due cards.
        var lines = await db.Rewards.AsNoTracking()
            .Where(r => r.LearnerId == learnerId && r.Xp > 0 && (r.Source == RewardSource.Lesson
                || r.Source == RewardSource.Challenge || r.Source == RewardSource.Review || r.Source == RewardSource.Boss))
            .Select(r => new { r.AtUtc, r.Source, r.SourceKey })
            .ToListAsync(ct);

        return Seasons.Count(lines
            .Where(r => r.SourceKey != RewardKeys.OpeningBalance)
            // A boss rematch's key carries its day; only the first win is new.
            .Where(r => r.Source != RewardSource.Boss || r.SourceKey?.Split(':').Length != 3)
            .Select(r => LearnerClock.DateOf(r.AtUtc, time)));
    }

    public static bool IsEarned(IReadOnlyDictionary<(string Season, DateOnly Start), int> counts, string seasonId) =>
        counts.Any(c => c.Key.Season == seasonId && c.Value >= Seasons.Target);
}
