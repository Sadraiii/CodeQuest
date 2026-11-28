namespace CodeQuest.Core.Entities;

public enum Difficulty
{
    Beginner = 1,
    Intermediate = 2,
    Advanced = 3,
}

/// <summary>A short, hands-on lesson inside a track.</summary>
public class Lesson
{
    public int Id { get; set; }
    public int TrackId { get; set; }
    public Track? Track { get; set; }

    public required string Slug { get; set; }
    public required string Title { get; set; }
    public required string Summary { get; set; }

    /// <summary>Position of the lesson within its track (1-based).</summary>
    public int Order { get; set; }

    public int XpReward { get; set; }
    public int EstimatedMinutes { get; set; }
    public Difficulty Difficulty { get; set; }

    /// <summary>The knowledge check the learner must pass to clear the lesson.</summary>
    public Question? Question { get; set; }
}
