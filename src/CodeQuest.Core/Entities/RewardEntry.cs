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
