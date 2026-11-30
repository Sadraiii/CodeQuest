namespace CodeQuest.Core.Progression;

/// <param name="FreezesUsed">Streak freezes spent to cover days missed since the last activity.</param>
public sealed record StreakUpdate(int Current, int Longest, DateOnly LastActiveOn, bool Extended, int FreezesUsed = 0);

public static partial class StreakRules
{
    /// <summary>
    /// Records practice on <paramref name="today"/>. The first activity of a day extends the streak if
    /// the learner practised yesterday, otherwise starts a new one. Later activity the same day changes nothing.
    /// Missed days are covered by streak freezes when there are enough of them; otherwise none are used.
    /// </summary>
    public static StreakUpdate RecordActivity(int current, int longest, DateOnly? lastActiveOn, DateOnly today, int freezes = 0)
    {
        if (lastActiveOn is { } last && last >= today)
        {
            return new StreakUpdate(Math.Max(current, 1), Math.Max(longest, Math.Max(current, 1)), last, Extended: false);
        }

        var missed = lastActiveOn is { } previous ? today.DayNumber - previous.DayNumber - 1 : int.MaxValue;
        if (current > 0 && missed <= freezes)
        {
            var kept = current + 1;
            return new StreakUpdate(kept, Math.Max(longest, kept), today, Extended: true, FreezesUsed: missed);
        }

        return new StreakUpdate(1, Math.Max(longest, 1), today, Extended: true);
    }
}
