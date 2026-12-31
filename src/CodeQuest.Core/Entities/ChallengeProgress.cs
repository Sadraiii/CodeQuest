namespace CodeQuest.Core.Entities;

/// <summary>The learner's history with one coding challenge (challenges themselves are content, keyed by slug).</summary>
public class ChallengeProgress : IChangeTracked
{
    public DateTime? UpdatedAtUtc { get; set; }

    public int Id { get; set; }
    public int LearnerId { get; set; }
    public required string ChallengeSlug { get; set; }

    public int FailedSubmissions { get; set; }
    public int HintsRevealed { get; set; }

    /// <summary>Revealing the solution before passing means the challenge pays no reward.</summary>
    public bool SolutionRevealed { get; set; }

    public DateTime? CompletedAtUtc { get; set; }
    public int XpEarned { get; set; }
}
