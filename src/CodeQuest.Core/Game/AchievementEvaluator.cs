using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

/// <summary>The numbers achievements are measured against.</summary>
public sealed record PlayerStats(
    int LessonsCompleted, int StreakDays, int Level, int BossesDefeated, int TracksCompleted, int ItemsOwned, int FirstTryAnswers)
{
    /// <summary>Slugs of the regions with every lesson cleared and the boss beaten.</summary>
    public IReadOnlySet<string> MasteredRegions { get; init; } = new HashSet<string>();
    public int DeeperMapsCleared { get; init; }
    public int CodeTasksPassed { get; init; }
    public int CardsMastered { get; init; }
    public int FlawlessBosses { get; init; }
    public int HardWonPasses { get; init; }
    public int FirstGoPasses { get; init; }
    public int RegionsVisited { get; init; }

    public int Get(Achievement achievement)
    {
        ArgumentNullException.ThrowIfNull(achievement);
        return achievement.Criterion == AchievementCriterion.RegionMastered
            ? MasteredRegions.Contains(AchievementRules.Region(achievement.Slug)) ? 1 : 0
            : Get(achievement.Criterion);
    }

    private int Get(AchievementCriterion criterion) => criterion switch
    {
        AchievementCriterion.DeeperMapsCleared => DeeperMapsCleared,
        AchievementCriterion.CodeTasksPassed => CodeTasksPassed,
        AchievementCriterion.CardsMastered => CardsMastered,
        AchievementCriterion.FlawlessBosses => FlawlessBosses,
        AchievementCriterion.HardWonPasses => HardWonPasses,
        AchievementCriterion.FirstGoPasses => FirstGoPasses,
        AchievementCriterion.RegionsVisited => RegionsVisited,
        AchievementCriterion.LessonsCompleted => LessonsCompleted,
        AchievementCriterion.StreakDays => StreakDays,
        AchievementCriterion.LevelReached => Level,
        AchievementCriterion.BossesDefeated => BossesDefeated,
        AchievementCriterion.TracksCompleted => TracksCompleted,
        AchievementCriterion.ItemsOwned => ItemsOwned,
        AchievementCriterion.FirstTryAnswers => FirstTryAnswers,
        _ => 0,
    };
}

public static class AchievementRules
{
    private const string RegionPrefix = "region-";

    public static string RegionSlug(string track) => RegionPrefix + track;

    public static string Region(string achievementSlug)
    {
        ArgumentNullException.ThrowIfNull(achievementSlug);
        return achievementSlug.StartsWith(RegionPrefix, StringComparison.Ordinal) ? achievementSlug[RegionPrefix.Length..] : "";
    }

    /// <summary>A hidden achievement shows that it exists, not how to earn it.</summary>
    public static bool IsHidden(AchievementCriterion criterion) => criterion is
        AchievementCriterion.FlawlessBosses or AchievementCriterion.HardWonPasses or
        AchievementCriterion.FirstGoPasses or AchievementCriterion.RegionsVisited;
}

public static class AchievementEvaluator
{
    /// <summary>Achievements whose threshold is now met and that aren't unlocked yet.</summary>
    public static IReadOnlyList<Achievement> NewlyEarned(
        IEnumerable<Achievement> all, IReadOnlySet<int> alreadyUnlocked, PlayerStats stats)
    {
        ArgumentNullException.ThrowIfNull(all);
        ArgumentNullException.ThrowIfNull(alreadyUnlocked);
        ArgumentNullException.ThrowIfNull(stats);

        return all
            .Where(a => !alreadyUnlocked.Contains(a.Id) && stats.Get(a) >= a.Threshold)
            .OrderBy(a => a.Id)
            .ToList();
    }

    /// <summary>How far along an achievement is, from 0 to 1.</summary>
    public static double Progress(Achievement achievement, PlayerStats stats)
    {
        ArgumentNullException.ThrowIfNull(achievement);
        ArgumentNullException.ThrowIfNull(stats);
        return achievement.Threshold <= 0 ? 1 : Math.Min(1, (double)stats.Get(achievement) / achievement.Threshold);
    }
}
