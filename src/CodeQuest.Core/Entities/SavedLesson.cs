namespace CodeQuest.Core.Entities;

/// <summary>A lesson the learner bookmarked. Keyed by slugs, so it means the same lesson in every copy of the database.</summary>
public class SavedLesson
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public required string TrackSlug { get; set; }
    public required string LessonSlug { get; set; }
    public DateTime SavedAtUtc { get; set; }
}
