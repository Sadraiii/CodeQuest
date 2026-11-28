using CodeQuest.Core.Dashboard;

namespace CodeQuest.Core.Tracks;

public sealed record TrackDetail(TrackProgressView Progress, string Description, IReadOnlyList<LessonStatusView> Lessons);

public sealed record LessonStatusView(LessonView Lesson, bool IsCompleted, bool IsNext);

/// <summary>Read access to the curriculum (tracks and lessons) and the learner's progress through it.</summary>
public interface ITrackService
{
    Task<IReadOnlyList<TrackDetail>> GetTracksAsync(CancellationToken cancellationToken = default);
}
