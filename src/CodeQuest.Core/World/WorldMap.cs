using CodeQuest.Core.Learning;

namespace CodeQuest.Core.World;

/// <summary>A code task from the region's character. Its title and text are in <c>WorldTasks</c>.</summary>
/// <param name="AfterLessons">How many lessons of the region must be cleared before the character asks.</param>
public sealed record SideQuest(string Slug, string Teaser, int AfterLessons);

/// <summary>Something to find once, by doing something in the region for the first time.</summary>
public sealed record Find(string Slug, string Name, string Text);

/// <summary>What a region has besides its lessons and boss. The drawings have the region's slug: see docs/design.md.</summary>
/// <param name="Place">Where the character is found, such as "Del's yard".</param>
/// <param name="Jars">Four variable names nobody should have used, for the jars in the secret room.</param>
/// <param name="Scrap">Two lines of code left on the screen in the secret room.</param>
public sealed record RegionExtras(
    string TrackSlug, string Name, string Place, string Greeting, IReadOnlyList<SideQuest> Quests,
    string SecretText, IReadOnlyList<string> Jars, IReadOnlyList<string> Scrap,
    IReadOnlyList<Find> Finds, string DeepBossSlug);

/// <summary>The bigger world. A region that isn't listed here works as before, with lessons and a boss only.</summary>
public static partial class WorldMap
{
    public const string TaskPrefix = "world.";
    public const string Secret = "secret";
    public const int QuestXp = 60;
    public const int SecretXp = 100;

    /// <summary>Code tasks passed in a region, without being shown the solution, before the wall of its secret room gives way.</summary>
    public const int TasksForSecret = 5;

    /// <summary>The same in a region: one taught as theory only has its three side quests to solve.</summary>
    public static int TasksFor(string trackSlug) => TheoryRegions.Contains(trackSlug) ? 2 : TasksForSecret;

    public static RegionExtras? For(string trackSlug) => All.FirstOrDefault(r => r.TrackSlug == trackSlug);

    public static string TaskSlug(string trackSlug, string quest) => $"{TaskPrefix}{trackSlug}.{quest}";

    public static bool IsDeepBoss(string bossSlug) => All.Any(r => r.DeepBossSlug == bossSlug);

    /// <summary>The region a world task belongs to, or null for any other task.</summary>
    public static RegionExtras? ForTask(string taskSlug) => All.FirstOrDefault(r => taskSlug.StartsWith(TaskSlug(r.TrackSlug, ""), StringComparison.Ordinal));
}
