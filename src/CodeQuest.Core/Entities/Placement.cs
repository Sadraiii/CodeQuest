namespace CodeQuest.Core.Entities;

/// <summary>
/// Where the level check let the learner start in a region: that lesson and every one before it are open.
/// It clears nothing and pays nothing. Keyed by slugs, like <see cref="SavedLesson"/>.
/// </summary>
public class Placement
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public required string TrackSlug { get; set; }
    public required string LessonSlug { get; set; }
    public DateTime TakenAtUtc { get; set; }
}
