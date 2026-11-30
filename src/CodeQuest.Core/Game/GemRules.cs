namespace CodeQuest.Core.Game;

/// <summary>
/// Gems are the rare currency. They're earned only by doing real work (passing a code task without
/// peeking, a first boss win, finishing a chapter) and spent on help or a streak freeze, never on XP.
/// </summary>
public static class GemRules
{
    /// <summary>Lessons per chapter. Clearing every lesson in a chapter unlocks its chest.</summary>
    public const int ChapterSize = 3;

    public const int ChestGold = 30;
    public const int ChestGems = 2;

    /// <summary>First clear of a code task or forge challenge, without revealing the solution.</summary>
    public const int CodeTaskGems = 1;

    public const int BossFirstWinGems = 3;

    /// <summary>Unlocks a solution before the usual two tries. The task then pays no XP, as with any revealed solution.</summary>
    public const int SolutionPeekCost = 1;

    public const int StreakFreezeCost = 3;
    public const int MaxStreakFreezes = 2;

    /// <summary>The chapter a lesson belongs to, from its 1-based order in the track.</summary>
    public static int ChapterOf(int lessonOrder)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(lessonOrder, 1);
        return ((lessonOrder - 1) / ChapterSize) + 1;
    }

    public static int ChapterCount(int lessonCount) => (lessonCount + ChapterSize - 1) / ChapterSize;
}
