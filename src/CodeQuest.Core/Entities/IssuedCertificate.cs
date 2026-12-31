namespace CodeQuest.Core.Entities;

/// <summary>
/// A region certificate the learner has earned, kept as it was on the day. It is never recalculated, so
/// lessons added to a region later don't take it away.
/// </summary>
public class IssuedCertificate
{
    public int Id { get; set; }

    /// <summary>The ID printed on the certificate. Unique across databases.</summary>
    public required string CertificateId { get; set; }

    public int LearnerId { get; set; }
    public required string TrackSlug { get; set; }

    /// <summary>The hero's name when the certificate was earned.</summary>
    public required string LearnerName { get; set; }

    /// <summary>The learner's local date of the lesson or boss that completed the region.</summary>
    public DateOnly EarnedOn { get; set; }

    public DateTime IssuedAtUtc { get; set; }

    /// <summary>The lessons the certificate covers.</summary>
    public List<string> LessonSlugs { get; set; } = [];

    public int CodeTasksPassed { get; set; }
    public required string BossSlug { get; set; }
    public int XpEarned { get; set; }
}
