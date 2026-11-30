namespace CodeQuest.Core.Entities;

/// <summary>A chapter chest the learner has opened. Each region's lessons are split into chapters of three.</summary>
public class ChestClaim
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public int TrackId { get; set; }
    public Track? Track { get; set; }

    /// <summary>1-based chapter within the track.</summary>
    public int Chapter { get; set; }

    public DateTime OpenedAtUtc { get; set; }
}
