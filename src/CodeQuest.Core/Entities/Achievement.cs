namespace CodeQuest.Core.Entities;

/// <summary>What an achievement measures.</summary>
public enum AchievementCriterion
{
    LessonsCompleted = 1,
    StreakDays = 2,
    LevelReached = 3,
    BossesDefeated = 4,
    TracksCompleted = 5,
    ItemsOwned = 6,
    FirstTryAnswers = 7,

    /// <summary>One region's lessons and boss; the achievement's slug says which.</summary>
    RegionMastered = 8,
    DeeperMapsCleared = 9,
    CodeTasksPassed = 10,
    CardsMastered = 11,
    FlawlessBosses = 12,
    HardWonPasses = 13,
    FirstGoPasses = 14,
    RegionsVisited = 15,
}

public class Achievement
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Icon { get; set; }
    public Rarity Rarity { get; set; }
    public AchievementCriterion Criterion { get; set; }
    public int Threshold { get; set; }
    public int XpReward { get; set; }
    public int GoldReward { get; set; }
}

public class LearnerAchievement
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public int AchievementId { get; set; }
    public Achievement? Achievement { get; set; }
    public DateTime UnlockedAtUtc { get; set; }
}
