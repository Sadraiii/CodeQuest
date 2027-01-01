namespace CodeQuest.Core.Learning;

/// <param name="From">The first day of the week.</param>
/// <param name="Total">Questions asked again that week. Zero when there was no practice.</param>
public sealed record RetentionWeek(DateOnly From, int Right, int Total)
{
    public int Percent => Total == 0 ? 0 : (int)Math.Round(100d * Right / Total);
}

/// <summary>How much is remembered when asked again, week by week.</summary>
public static class RetentionRules
{
    public const int MinimumDays = 28;
    public const int Weeks = 8;

    /// <param name="first">The day of the first answer in the history, or null when it is empty.</param>
    /// <param name="recalls">Answers to questions asked again: review, practice and bosses.</param>
    /// <returns>Oldest week first; empty until there are four weeks of history.</returns>
    public static IReadOnlyList<RetentionWeek> Build(DateOnly? first, IEnumerable<(DateOnly Day, bool Correct)> recalls, DateOnly today)
    {
        if (first is not { } start || today.DayNumber - start.DayNumber < MinimumDays) { return []; }

        var all = recalls.ToList();
        var count = Math.Min(Weeks, (today.DayNumber - start.DayNumber) / 7 + 1);
        return [.. Enumerable.Range(0, count).Reverse().Select(back =>
        {
            var from = today.AddDays(-7 * back - 6);
            var week = all.Where(r => r.Day >= from && r.Day <= from.AddDays(6)).ToList();
            return new RetentionWeek(from, week.Count(r => r.Correct), week.Count);
        })];
    }
}
