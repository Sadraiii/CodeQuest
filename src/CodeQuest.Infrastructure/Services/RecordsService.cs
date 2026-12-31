using CodeQuest.Core.Game;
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
        var issued = await db.Certificates.AsNoTracking().Where(c => c.LearnerId == learner.Id)
            .ToDictionaryAsync(c => c.TrackSlug, cancellationToken);
        var standings = await CertificateIssuer.GetStandingsAsync(db, learner.Id, cancellationToken);
        var bossNames = await db.Bosses.AsNoTracking().ToDictionaryAsync(b => b.Slug, b => b.Name, cancellationToken);

        return [.. standings.Select(now =>
        {
            var track = now.Track;
            // An issued certificate is shown as it was stored, whatever the region looks like today.
            if (issued.TryGetValue(track.Slug, out var c))
            {
                return new CertificateView(
                    track.Slug, T(track.Name), T(track.Region), track.AccentColor, c.LearnerName,
                    c.LessonSlugs.Count, c.LessonSlugs.Count, c.CodeTasksPassed,
                    true, bossNames.TryGetValue(c.BossSlug, out var name) ? T(name) : null, c.XpEarned, c.EarnedOn, c.CertificateId);
            }

            return new CertificateView(
                track.Slug, T(track.Name), T(track.Region), track.AccentColor, learner.DisplayName,
                now.LessonsCleared, now.LessonSlugs.Count, now.CodeTasksPassed,
                now.BossDefeated, now.Boss is null ? null : T(now.Boss.Name), now.XpEarned, EarnedOn: null, CertificateId: null);
        })];
    }
}
