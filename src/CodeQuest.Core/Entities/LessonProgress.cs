namespace CodeQuest.Core.Entities;

/// <summary>How far the learner got through a lesson's steps, so they can pick up where they left off.</summary>
public class LessonProgress
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }

    /// <summary>The step the learner is on (0-based). The trial counts as the step after the last note.</summary>
    public int Step { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
