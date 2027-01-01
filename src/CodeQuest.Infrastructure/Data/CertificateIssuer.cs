using CodeQuest.Core.Entities;
using CodeQuest.Core.Learning;
using CodeQuest.Core.World;
using CodeQuest.Infrastructure.Content.Exercises;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Data;

/// <summary>Where the learner stands on one region's certificate today.</summary>
internal sealed record CertificateStanding(
    Track Track, IReadOnlyList<string> LessonSlugs, int LessonsCleared, int CodeTasksPassed,
    Boss? Boss, bool BossDefeated, int XpEarned, DateTime? EarnedAtUtc);

/// <summary>Works out which certificates are earned and stores each one the first time it is.</summary>
internal static class CertificateIssuer
{
    public static async Task<IReadOnlyList<CertificateStanding>> GetStandingsAsync(CodeQuestDbContext db, int learnerId, CancellationToken ct)
    {
        var tracks = await db.Tracks.AsNoTracking().Include(t => t.Lessons).OrderBy(t => t.SortOrder).ToListAsync(ct);
        var completions = await db.LessonCompletions.AsNoTracking().Where(c => c.LearnerId == learnerId)
            .Select(c => new { c.LessonId, c.CompletedAtUtc, c.XpEarned })
            .ToListAsync(ct);
        var bosses = await db.Bosses.AsNoTracking().ToListAsync(ct);
        var victories = await db.BossVictories.AsNoTracking().Where(v => v.LearnerId == learnerId)
            .Select(v => new { v.BossId, v.DefeatedAtUtc })
            .ToListAsync(ct);
        var tasks = await db.ChallengeProgress.AsNoTracking()
            .Where(p => p.LearnerId == learnerId && p.CompletedAtUtc != null)
            .Select(p => p.ChallengeSlug)
            .ToListAsync(ct);

        return [.. tracks.Select(track =>
        {
            // A certificate covers the region itself; its deeper map is extra.
            var region = MapAreas.Split(track.Slug, [.. track.Lessons.OrderBy(l => l.Order)], l => l.Slug).Region;
            var ids = region.Select(l => l.Id).ToHashSet();
            var mine = completions.Where(c => ids.Contains(c.LessonId)).ToList();
            var boss = bosses.FirstOrDefault(b => b.TrackId == track.Id && !WorldMap.IsDeepBoss(b.Slug));
            var won = boss is null ? null : victories.Where(v => v.BossId == boss.Id).OrderBy(v => v.DefeatedAtUtc).FirstOrDefault();
            var allCleared = region.Count > 0 && mine.Count >= region.Count;

            return new CertificateStanding(
                track, [.. region.Select(l => l.Slug)], mine.Count,
                region.Count(l => tasks.Contains(LessonExerciseCatalog.SlugFor(track.Slug, l.Slug))),
                boss, won is not null, mine.Sum(c => c.XpEarned),
                allCleared && won is not null ? new[] { mine.Max(c => c.CompletedAtUtc), won.DefeatedAtUtc }.Max() : null);
        })];
    }

    /// <summary>Stores a certificate for every region that is earned and doesn't have one yet.</summary>
    public static async Task IssueMissingAsync(CodeQuestDbContext db, TimeProvider time, CancellationToken ct)
    {
        foreach (var learner in await db.Learners.AsNoTracking().ToListAsync(ct))
        {
            var issued = (await db.Certificates.Where(c => c.LearnerId == learner.Id).Select(c => c.TrackSlug).ToListAsync(ct)).ToHashSet();
            foreach (var standing in await GetStandingsAsync(db, learner.Id, ct))
            {
                if (standing.EarnedAtUtc is not { } earnedAt || issued.Contains(standing.Track.Slug)) { continue; }

                var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(earnedAt, DateTimeKind.Utc), time.LocalTimeZone);
                db.Certificates.Add(new IssuedCertificate
                {
                    CertificateId = NewId(),
                    LearnerId = learner.Id,
                    TrackSlug = standing.Track.Slug,
                    LearnerName = learner.DisplayName,
                    EarnedOn = DateOnly.FromDateTime(local),
                    IssuedAtUtc = time.GetUtcNow().UtcDateTime,
                    LessonSlugs = [.. standing.LessonSlugs],
                    CodeTasksPassed = standing.CodeTasksPassed,
                    BossSlug = standing.Boss!.Slug,
                    XpEarned = standing.XpEarned,
                });
            }
        }

        await db.SaveChangesAsync(ct);
    }

    private static string NewId()
    {
        var hex = Guid.NewGuid().ToString("N").ToUpperInvariant();
        return $"CQ-{hex[..4]}-{hex[4..8]}-{hex[8..12]}";
    }
}
