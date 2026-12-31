namespace CodeQuest.Core.Entities;

public enum QuestKind
{
    Daily = 1,
    Main = 2,
    Side = 3,
    Boss = 4,
    Project = 5,

    /// <summary>Starts again every Monday.</summary>
    Weekly = 6,

    /// <summary>Starts again on the 1st.</summary>
    Monthly = 7,
}

/// <summary>What a quest counts, so progress can be worked out from the learner's activity.</summary>
public enum QuestMetric
{
    LessonsCompleted = 1,
    XpEarned = 2,
    /// <summary>Consecutive days of practice (the current streak).</summary>
    DaysActive = 3,

    /// <summary>Bosses defeated (in the quest's track, if it has one).</summary>
    BossesDefeated = 4,

    /// <summary>Review cards answered (daily quests count today's).</summary>
    CardsReviewed = 5,

    /// <summary>Coding challenges passed.</summary>
    ChallengesCompleted = 6,

    /// <summary>Days in the week or month with a lesson, code task, review or boss win.</summary>
    PracticeDays = 7,
}

/// <summary>A goal that rewards XP, e.g. "Complete 2 lessons today".</summary>
public class Quest
{
    public int Id { get; set; }

    /// <summary>The quest's stable name. Null only until the seeder names a quest from an older database.</summary>
    public string? Slug { get; set; }

    public required string Title { get; set; }
    public required string Description { get; set; }
    public QuestKind Kind { get; set; }
    public QuestMetric Metric { get; set; }
    public int XpReward { get; set; }
    public int GoldReward { get; set; }

    /// <summary>A line of story that frames the quest.</summary>
    public string? Story { get; set; }

    /// <summary>How many steps are needed to finish the quest.</summary>
    public int Target { get; set; } = 1;

    public required string Icon { get; set; }

    /// <summary>Optional track this quest belongs to.</summary>
    public int? TrackId { get; set; }
    public Track? Track { get; set; }
}
