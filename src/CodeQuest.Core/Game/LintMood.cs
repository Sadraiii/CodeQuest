using CodeQuest.Core.Progression;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Core.Game;

/// <summary>How Lint sits and, when there is something worth saying, what Lint says.</summary>
/// <param name="Pose">A sprite name, see docs/design.md.</param>
public sealed record LintFeeling(string Pose, string? Line = null);

/// <summary>Lint's mood, worked out from the streak and from how a code task is going.</summary>
public static class LintMood
{
    /// <summary>Missed days after which Lint has dozed off.</summary>
    public const int AwayDays = 3;

    /// <summary>A streak worth cheering.</summary>
    public const int CheerStreak = 3;

    /// <summary>Failed submissions on one task before Lint says something about it.</summary>
    public const int StuckAfter = 3;

    /// <summary>On Home. <paramref name="lastActiveOn"/> is null for a new hero.</summary>
    public static LintFeeling AtHome(StreakInfo streak, DateOnly? lastActiveOn, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(streak);
        if (lastActiveOn is not { } last)
        {
            return new("lint");
        }

        var away = today.DayNumber - last.DayNumber;
        var feeling = streak.State switch
        {
            StreakState.Safe when streak.Days >= CheerStreak => new LintFeeling("lint-cheer", T("{0} days in a row. Lint is counting.", streak.Days)),
            StreakState.AtRisk when streak.Days >= 2 => new("lint-hint", T("Your {0}-day streak needs one lesson, task or review today.", streak.Days)),
            StreakState.None when away >= AwayDays => new("lint-rest", T("{0} days away. Lint had a nap and kept your tunnel dug.", away)),
            _ => new("lint"),
        };

        // On the day a round of quests starts, Lint says so, unless there is already something to say.
        return feeling.Line is not null ? feeling
            : today.Day == 1 ? feeling with { Line = T("A new month. Lint pinned up new monthly quests.") }
            : today.DayOfWeek == DayOfWeek.Monday ? feeling with { Line = T("A fresh week. Lint pinned up new weekly quests.") }
            : feeling;
    }

    /// <summary>After a code task is submitted. <paramref name="failed"/> counts failed submissions so far.</summary>
    public static string? AfterSubmit(bool passed, bool firstClear, int failed)
    {
        if (passed)
        {
            return !firstClear ? null
                : failed == 0 ? T("First go. Lint found nothing to eat.")
                : failed >= StuckAfter ? T("That one fought back, and you won.")
                : null;
        }

        return failed >= StuckAfter ? T("{0} tries in. Each one has told you something, and a hint is there if you want it.", failed) : null;
    }
}
