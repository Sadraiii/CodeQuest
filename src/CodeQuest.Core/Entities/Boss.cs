namespace CodeQuest.Core.Entities;

/// <summary>A region's guardian. Beat it by answering review questions from the lessons you've cleared.</summary>
public class Boss
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public int TrackId { get; set; }
    public Track? Track { get; set; }

    public required string Name { get; set; }
    public required string Epithet { get; set; }
    public required string Lore { get; set; }

    /// <summary>Correct answers needed to win.</summary>
    public int Hp { get; set; }

    /// <summary>Lessons in the track the learner must clear before the boss can be challenged.</summary>
    public int UnlockAfterLessons { get; set; }

    public int XpReward { get; set; }
    public int GoldReward { get; set; }

    /// <summary>Item dropped the first time the boss is defeated.</summary>
    public int? LootItemId { get; set; }
    public Item? LootItem { get; set; }
}

public class BossVictory
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public int BossId { get; set; }
    public Boss? Boss { get; set; }
    public DateTime DefeatedAtUtc { get; set; }
    public int HeartsLeft { get; set; }
}
