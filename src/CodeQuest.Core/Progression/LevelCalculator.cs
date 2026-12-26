using CodeQuest.Core.Localization;

namespace CodeQuest.Core.Progression;

/// <summary>Where a learner stands within the level curve.</summary>
/// <param name="Level">Current level, starting at 1.</param>
/// <param name="XpIntoLevel">XP earned since reaching the current level.</param>
/// <param name="XpForNextLevel">XP needed to go from the current level to the next.</param>
/// <param name="Title">Rank title shown next to the level.</param>
public sealed record LevelInfo(int Level, int XpIntoLevel, int XpForNextLevel, string Title)
{
    /// <summary>Progress toward the next level, from 0 to 1.</summary>
    public double Progress => XpForNextLevel == 0 ? 0 : (double)XpIntoLevel / XpForNextLevel;

    public int XpToNextLevel => XpForNextLevel - XpIntoLevel;
}

/// <summary>
/// The level curve. Going from level n to n+1 costs <c>100 * n</c> XP, so early levels come quickly
/// and later ones take more work: L2 at 100 XP, L3 at 300, L4 at 600, L5 at 1,000, L10 at 4,500.
/// </summary>
public static class LevelCalculator
{
    public const int XpStep = 100;
    public const int MaxLevel = 100;

    private static readonly (int MinLevel, string Title)[] Ranks =
    [
        (1, "Novice"),
        (3, "Apprentice"),
        (6, "Adept"),
        (10, "Journeyman"),
        (15, "Expert"),
        (25, "Master"),
        (40, "Grandmaster"),
    ];

    /// <summary>Total XP needed to reach <paramref name="level"/> from zero.</summary>
    public static int TotalXpForLevel(int level)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
        return XpStep * level * (level - 1) / 2;
    }

    public static LevelInfo FromTotalXp(int totalXp)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(totalXp);

        var level = 1;
        while (level < MaxLevel && totalXp >= TotalXpForLevel(level + 1))
        {
            level++;
        }

        if (level == MaxLevel)
        {
            return new LevelInfo(level, 0, 0, TitleFor(level));
        }

        var floor = TotalXpForLevel(level);
        var next = TotalXpForLevel(level + 1);
        return new LevelInfo(level, totalXp - floor, next - floor, TitleFor(level));
    }

    public static string TitleFor(int level) =>
        Lang.T(Ranks.Last(rank => level >= rank.MinLevel).Title);
}
