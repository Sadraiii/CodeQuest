using CodeQuest.Core.Dashboard;

namespace CodeQuest.Core.Tracks;

public sealed record TrackDetail(TrackProgressView Progress, string Description, IReadOnlyList<LessonStatusView> Lessons);

public sealed record LessonStatusView(LessonView Lesson, bool IsCompleted, bool IsNext, bool IsSaved = false, bool IsSkipped = false)
{
    /// <summary>Can be taken: cleared, next in line, or passed over by the level check.</summary>
    public bool IsOpen => IsCompleted || IsNext || IsSkipped;
}

/// <summary>Read access to the curriculum (tracks and lessons) and the learner's progress through it.</summary>
public interface ITrackService
{
    Task<IReadOnlyList<TrackDetail>> GetTracksAsync(CancellationToken cancellationToken = default);

    Task<bool> IsSavedAsync(string trackSlug, string lessonSlug, CancellationToken cancellationToken = default);

    /// <summary>Puts a lesson on the learner's list of saved lessons, or takes it off.</summary>
    Task SetSavedAsync(string trackSlug, string lessonSlug, bool saved, CancellationToken cancellationToken = default);
}
