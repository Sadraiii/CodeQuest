using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Content.Exercises;
using CodeQuest.Infrastructure.Data;
using static CodeQuest.Core.Localization.Lang;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

public sealed class RecordsService(IDbContextFactory<CodeQuestDbContext> dbFactory, TimeProvider time) : IRecordsService
{
    public async Task<LeagueView> GetLeagueAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var today = LearnerClock.Today(time);
        var thisWeek = LeagueRules.WeekStart(today);

        // XP earned (never spent), by the local week it was earned in.
        var earned = await db.Rewards.AsNoTracking()
            .Where(r => r.LearnerId == learner.Id && r.Xp > 0)
            .Select(r => new { r.AtUtc, r.Xp })
            .ToListAsync(cancellationToken);
        var byWeek = earned
            .GroupBy(r => LeagueRules.WeekStart(DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(r.AtUtc, DateTimeKind.Utc), time.LocalTimeZone))))
            .ToDictionary(g => g.Key, g => g.Sum(r => r.Xp));

        var weeks = Enumerable.Range(0, LeagueRules.WeeksShown)
            .Select(i => thisWeek.AddDays(-7 * (LeagueRules.WeeksShown - 1 - i)))
            .Select(start => new WeekXp(start, byWeek.GetValueOrDefault(start)))
            .ToList();
        var current = weeks[^1].Xp;
        var past = byWeek.Where(w => w.Key < thisWeek).ToList();

        var table = new List<LeagueEntry> { new(learner.DisplayName, T("This week"), current, IsYou: true) };
        if (past.Count > 0)
        {
            var lastWeek = thisWeek.AddDays(-7);
            var best = past.MaxBy(w => w.Value);
            table.Add(new(T("Last week's you"), T("Week of {0}", ShortDate(lastWeek)), byWeek.GetValueOrDefault(lastWeek), IsYou: false));

            // The same week never races twice, and the average waits until there are four weeks to average.
            if (best.Key != lastWeek)
            {
                table.Add(new(T("Your best week"), T("Week of {0}", ShortDate(best.Key)), best.Value, IsYou: false));
            }

            var recent = weeks.Take(weeks.Count - 1).TakeLast(4).ToList();
            if (past.Min(w => w.Key) <= recent[0].Start)
            {
                table.Add(new(T("Your 4-week average"), T("Recent form"), recent.Sum(w => w.Xp) / recent.Count, IsYou: false));
            }
        }

        // Ties go to you: matching a ghost counts as catching it.
        table = [.. table.OrderByDescending(e => e.Xp).ThenByDescending(e => e.IsYou)];

        return new LeagueView(
            current, LeagueRules.TierFor(current), LeagueRules.NextThreshold(current),
            thisWeek.AddDays(7).DayNumber - today.DayNumber, weeks, table);
    }

    public async Task<IReadOnlyList<CertificateView>> GetCertificatesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false);
        var tracks = await db.Tracks.AsNoTracking().Include(t => t.Lessons).OrderBy(t => t.SortOrder).ToListAsync(cancellationToken);
        var completions = await db.LessonCompletions.AsNoTracking().Where(c => c.LearnerId == learner.Id)
            .Select(c => new { c.LessonId, c.CompletedAtUtc, c.XpEarned })
            .ToListAsync(cancellationToken);
        var bosses = await db.Bosses.AsNoTracking().ToListAsync(cancellationToken);
        var victories = await db.BossVictories.AsNoTracking().Where(v => v.LearnerId == learner.Id)
            .Select(v => new { v.BossId, v.DefeatedAtUtc })
            .ToListAsync(cancellationToken);
        var tasks = await db.ChallengeProgress.AsNoTracking()
            .Where(p => p.LearnerId == learner.Id && p.CompletedAtUtc != null)
            .Select(p => p.ChallengeSlug)
            .ToListAsync(cancellationToken);

        return [.. tracks.Select(track =>
        {
            // A certificate covers the region itself. Its deeper map is extra, so certificates already earned stay earned.
            var region = MapAreas.Split(track.Slug, [.. track.Lessons.OrderBy(l => l.Order)], l => l.Slug).Region;
            var ids = region.Select(l => l.Id).ToHashSet();
            var mine = completions.Where(c => ids.Contains(c.LessonId)).ToList();
            var boss = bosses.FirstOrDefault(b => b.TrackId == track.Id);
            var won = boss is null ? null : victories.Where(v => v.BossId == boss.Id).OrderBy(v => v.DefeatedAtUtc).FirstOrDefault();
            var allCleared = region.Count > 0 && mine.Count >= region.Count;

            DateOnly? earnedOn = allCleared && won is not null
                ? LocalDate(new[] { mine.Max(c => c.CompletedAtUtc), won.DefeatedAtUtc }.Max())
                : null;

            return new CertificateView(
                track.Slug, T(track.Name), T(track.Region), track.AccentColor, learner.DisplayName,
                mine.Count, region.Count, region.Count(l => tasks.Contains(LessonExerciseCatalog.SlugFor(track.Slug, l.Slug))),
                won is not null, boss is null ? null : T(boss.Name), mine.Sum(c => c.XpEarned), earnedOn);
        })];
    }

    private DateOnly LocalDate(DateTime utc) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), time.LocalTimeZone));
}
