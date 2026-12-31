namespace CodeQuest.Core.Game;

public enum LeagueTier
{
    Bronze = 0,
    Silver = 1,
    Gold = 2,
    Sapphire = 3,
    Diamond = 4,
}

/// <summary>
/// The weekly league. CodeQuest runs for one person, so you race your own past: this week's XP
/// against last week, your best week and your recent average. Weeks start on Monday, local time.
/// </summary>
public static class LeagueRules
{
    /// <summary>Weekly XP needed for each tier, Bronze first.</summary>
    public static IReadOnlyList<int> Thresholds { get; } = [0, 150, 400, 800, 1500];

    /// <summary>How many weeks the league looks back over, this week included.</summary>
    public const int WeeksShown = 8;

    public static LeagueTier TierFor(int weeklyXp)
    {
        var tier = 0;
        for (var i = 0; i < Thresholds.Count; i++)
        {
            if (weeklyXp >= Thresholds[i]) { tier = i; }
        }

        return (LeagueTier)tier;
    }

    /// <summary>XP needed for the next tier up, or null at the top.</summary>
    public static int? NextThreshold(int weeklyXp) => Thresholds.Where(t => t > weeklyXp).Select(t => (int?)t).FirstOrDefault();

    public static DateOnly WeekStart(DateOnly day) => day.AddDays(-(((int)day.DayOfWeek + 6) % 7));
}

public sealed record WeekXp(DateOnly Start, int Xp);

/// <summary>One line of the league table: you this week, or a ghost of one of your past weeks.</summary>
public sealed record LeagueEntry(string Name, string Note, int Xp, bool IsYou);

/// <param name="Weeks">The last <see cref="LeagueRules.WeeksShown"/> weeks, oldest first; the last is this week.</param>
/// <param name="Table">You and your ghosts, most XP first.</param>
public sealed record LeagueView(
    int ThisWeekXp, LeagueTier Tier, int? NextTierXp, int DaysLeft, IReadOnlyList<WeekXp> Weeks, IReadOnlyList<LeagueEntry> Table)
{
    public int Rank => Table.ToList().FindIndex(e => e.IsYou) + 1;
}

/// <summary>
/// A region's certificate: earned by clearing every lesson and defeating its boss. Once earned it has an ID
/// and its numbers no longer change.
/// </summary>
public sealed record CertificateView(
    string TrackSlug, string TrackName, string Region, string AccentColor, string LearnerName,
    int LessonsCleared, int LessonCount, int CodeTasksPassed, bool BossDefeated, string? BossName, int XpEarned, DateOnly? EarnedOn, string? CertificateId)
{
    public bool Earned => EarnedOn is not null;
}

/// <summary>Longer-term records: the weekly league and region certificates.</summary>
public interface IRecordsService
{
    Task<LeagueView> GetLeagueAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CertificateView>> GetCertificatesAsync(CancellationToken cancellationToken = default);
}
