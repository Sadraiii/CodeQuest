namespace CodeQuest.Core.Entities;

/// <summary>Records that a learner finished a lesson and the XP they earned for it.</summary>
public class LessonCompletion
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public Learner? Learner { get; set; }
    public int LessonId { get; set; }
    public Lesson? Lesson { get; set; }
    public DateTime CompletedAtUtc { get; set; }
    public int XpEarned { get; set; }
}
