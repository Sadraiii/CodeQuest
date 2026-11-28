namespace CodeQuest.Core.Entities;

/// <summary>A quest reward the learner has collected. Daily quests can be claimed once per day, others once.</summary>
public class QuestClaim
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public int QuestId { get; set; }
    public Quest? Quest { get; set; }

    /// <summary>The learner's local day the claim was made.</summary>
    public DateOnly ClaimedOn { get; set; }

    public DateTime ClaimedAtUtc { get; set; }
}
