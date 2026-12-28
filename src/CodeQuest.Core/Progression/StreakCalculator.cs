namespace CodeQuest.Core.Progression;

public enum StreakState
{
    /// <summary>No streak yet, or it has lapsed.</summary>
    None,

    /// <summary>The learner was active today.</summary>
    Safe,

    /// <summary>The learner was active yesterday but not yet today: practise today to keep it.</summary>
    AtRisk,
}

public sealed record StreakInfo(int Days, int Longest, StreakState State);

/// <summary>Works out the streak to show, given the stored streak and the last active day.</summary>
public static class StreakCalculator
{
    /// <param name="freezes">Streak freezes held: each covers one missed day, so the streak isn't lost yet.</param>
    public static StreakInfo Evaluate(int storedStreak, int longestStreak, DateOnly? lastActiveOn, DateOnly today, int freezes = 0)
    {
        if (lastActiveOn is null || storedStreak <= 0)
        {
            return new StreakInfo(0, longestStreak, StreakState.None);
        }

        var gap = today.DayNumber - lastActiveOn.Value.DayNumber;
        return gap switch
        {
            <= 0 => new StreakInfo(storedStreak, longestStreak, StreakState.Safe),
            _ when gap - 1 <= freezes => new StreakInfo(storedStreak, longestStreak, StreakState.AtRisk),
            _ => new StreakInfo(0, longestStreak, StreakState.None),
        };
    }
}
