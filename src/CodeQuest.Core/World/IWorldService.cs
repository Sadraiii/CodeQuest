namespace CodeQuest.Core.World;

public enum WorldTaskStatus
{
    Locked,
    Open,
    Done,
}

/// <param name="LessonsLeft">Lessons still to clear in the region before the character asks. 0 once it's open.</param>
public sealed record SideQuestView(string Slug, string Title, string Teaser, int XpReward, WorldTaskStatus Status, int LessonsLeft);

/// <param name="FoundAtUtc">Null while it hasn't been found.</param>
public sealed record FindView(string Slug, string Name, string Text, DateTime? FoundAtUtc)
{
    public bool IsFound => FoundAtUtc is not null;
}

/// <param name="Title">The title of the task in the room.</param>
/// <param name="FoundAtUtc">Null while the wall is still there.</param>
public sealed record SecretRoomView(
    string Title, string Text, int XpReward, DateTime? FoundAtUtc, bool IsDone, IReadOnlyList<string> Jars, IReadOnlyList<string> Scrap)
{
    public bool IsFound => FoundAtUtc is not null;
}

/// <summary>What one region has besides its lessons and bosses, and how far the learner is with it.</summary>
public sealed record RegionWorldView(
    string TrackSlug, string TrackName, string Region, string Name, string Place, string Greeting,
    IReadOnlyList<SideQuestView> Quests, IReadOnlyList<FindView> Finds, SecretRoomView Secret)
{
    public int QuestsOpen => Quests.Count(q => q.Status == WorldTaskStatus.Open);
    public int FindsFound => Finds.Count(f => f.IsFound);
}

public interface IWorldService
{
    /// <summary>Every region that has a character, in map order.</summary>
    Task<IReadOnlyList<RegionWorldView>> GetRegionsAsync(CancellationToken cancellationToken = default);

    Task<RegionWorldView?> GetRegionAsync(string trackSlug, CancellationToken cancellationToken = default);
}
