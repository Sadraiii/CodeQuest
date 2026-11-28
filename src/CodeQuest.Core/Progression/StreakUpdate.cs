namespace CodeQuest.Core.Progression;

public sealed record StreakUpdate(int Current, int Longest, DateOnly LastActiveOn, bool Extended);

public static partial class StreakRules
{
    /// <summary>
    /// Records practice on <paramref name="today"/>. The first activity of a day extends the streak if
    /// the learner practised yesterday, otherwise starts a new one. Later activity the same day changes nothing.
    /// </summary>
    public static StreakUpdate RecordActivity(int current, int longest, DateOnly? lastActiveOn, DateOnly today)
    {
        if (lastActiveOn is { } last && last >= today)
        {
            return new StreakUpdate(Math.Max(current, 1), Math.Max(longest, Math.Max(current, 1)), last, Extended: false);
        }

        var next = lastActiveOn is { } previous && previous.AddDays(1) == today ? current + 1 : 1;
        return new StreakUpdate(next, Math.Max(longest, next), today, Extended: true);
    }
}
