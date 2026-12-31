namespace CodeQuest.Core.Entities;

public enum RewardSource
{
    Lesson = 1,
    Quest = 2,
    Boss = 3,
    Achievement = 4,
    Shop = 5,
    Review = 6,
    Challenge = 7,
    Chest = 8,
}

/// <summary>
/// One line in the learner's ledger: every XP and gold change is recorded here, so totals can be
/// explained ("+75 XP for clearing Loops") and daily figures computed.
/// </summary>
public class RewardEntry
{
    public int Id { get; set; }

    /// <summary>Unique across databases, so ledgers can be combined without counting a line twice.</summary>
    public Guid GlobalId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// What earned or cost it, by slug (see <c>RewardKeys</c>). Null for purchases that can repeat and for
    /// older lines whose cause can't be told.
    /// </summary>
    public string? SourceKey { get; set; }

    public int LearnerId { get; set; }
    public int Xp { get; set; }

    /// <summary>Gold gained (positive) or spent (negative).</summary>
    public int Gold { get; set; }

    /// <summary>Gems gained (positive) or spent (negative).</summary>
    public int Gems { get; set; }

    public RewardSource Source { get; set; }
    public required string Description { get; set; }
    public DateTime AtUtc { get; set; }
}
