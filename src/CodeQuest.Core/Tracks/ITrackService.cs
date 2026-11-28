using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Tracks;

public sealed record TrackDetail(TrackProgressView Progress, string Description, IReadOnlyList<LessonStatusView> Lessons);

public sealed record LessonStatusView(LessonView Lesson, bool IsCompleted, bool IsNext);

public sealed record QuestView(int Id, string Title, string Description, QuestKind Kind, string Icon, int XpReward, int Target, string? TrackName);

/// <summary>Read access to the curriculum (tracks, lessons, quests) and the learner's progress through it.</summary>
public interface ITrackService
{
    Task<IReadOnlyList<TrackDetail>> GetTracksAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<QuestView>> GetQuestsAsync(CancellationToken cancellationToken = default);
}
