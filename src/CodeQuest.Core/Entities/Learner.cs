namespace CodeQuest.Core.Entities;

/// <summary>The person using CodeQuest. The app is single-user (localhost) for now.</summary>
public class Learner : IChangeTracked
{
    public DateTime? UpdatedAtUtc { get; set; }

    /// <summary>When progress was last reset, so older progress from elsewhere isn't brought back.</summary>
    public DateTime? ResetAtUtc { get; set; }

    public int Id { get; set; }
    public required string DisplayName { get; set; }
    public int TotalXp { get; set; }
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }

    /// <summary>The last calendar day (local) the learner did something that counts toward a streak.</summary>
    public DateOnly? LastActiveOn { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    /// <summary>The hero's class. <see cref="HeroClass.None"/> until the learner creates their hero.</summary>
    public HeroClass Class { get; set; }

    public int Gold { get; set; }

    /// <summary>The rare currency: earned by clearing code tasks, bosses and chapter chests; spent on supplies.</summary>
    public int Gems { get; set; }

    /// <summary>Streak freezes held. Each one covers a single missed day, used up automatically.</summary>
    public int StreakFreezes { get; set; }

    /// <summary>What the hero wears, title and frame included.</summary>
    public ICollection<Equipment> Equipment { get; } = [];

    // The two columns below are how title and frame were stored before <see cref="Equipment"/>.
    // Nothing reads them; they stay so that upgrading never loses anything.
    public int? EquippedTitleId { get; set; }
    public Item? EquippedTitle { get; set; }

    public int? EquippedFrameId { get; set; }
    public Item? EquippedFrame { get; set; }

    public ICollection<LessonCompletion> Completions { get; } = [];
}
