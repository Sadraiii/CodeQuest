using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

/// <summary>The numbers achievements are measured against.</summary>
public sealed record PlayerStats(
    int LessonsCompleted, int StreakDays, int Level, int BossesDefeated, int TracksCompleted, int ItemsOwned, int FirstTryAnswers)
{
    public int Get(AchievementCriterion criterion) => criterion switch
    {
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
            .Where(a => !alreadyUnlocked.Contains(a.Id) && stats.Get(a.Criterion) >= a.Threshold)
            .OrderBy(a => a.Id)
            .ToList();
    }

    /// <summary>How far along an achievement is, from 0 to 1.</summary>
    public static double Progress(Achievement achievement, PlayerStats stats)
    {
        ArgumentNullException.ThrowIfNull(achievement);
        ArgumentNullException.ThrowIfNull(stats);
        return achievement.Threshold <= 0 ? 1 : Math.Min(1, (double)stats.Get(achievement.Criterion) / achievement.Threshold);
    }
}
