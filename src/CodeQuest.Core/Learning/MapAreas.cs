namespace CodeQuest.Core.Learning;

/// <summary>A second, deeper map in a region. It starts at <paramref name="FirstLesson"/> and runs to the track's last lesson.</summary>
/// <param name="OwnChapters">Chests count the deeper map on its own, so the region's last, short chapter doesn't grow.</param>
public sealed record MapArea(string TrackSlug, string Name, string Lore, string FirstLesson, bool OwnChapters = false);

public static class MapAreas
{
    public static IReadOnlyList<MapArea> Deep { get; } =
    [
        new("python", "The Deep Woods", "Python you can put off for a while. It starts with generators.", "iterators-and-generators"),
        new("csharp", "The High Keep", "The Citadel's upper floor. It starts with interfaces.", "interfaces-and-polymorphism"),
        new("blazor", "The Master Foundry", "For components that have to remember things and still render fast.", "component-lifecycle"),
        new("rest-apis", "The Far Frontier", "Past the gates, clients retry. Some of them retry a lot.", "controllers"),
        new("cybersecurity", "The Lower Cellars", "Old code lives down here, and some of it still runs. It starts with signatures.", "hashes-and-signatures", OwnChapters: true),
        new("machine-learning", "The Dark Dome", "Where the big telescope is. It starts with testing a model more than once.", "cross-validation", OwnChapters: true),
    ];

    public static MapArea? For(string trackSlug) => Deep.FirstOrDefault(a => a.TrackSlug == trackSlug);

    /// <summary>A track's lessons, in order, in the groups that each have a chest.</summary>
    public static IReadOnlyList<T[]> Chapters<T>(string trackSlug, IReadOnlyList<T> lessons, Func<T, string> slug, int size)
    {
        if (For(trackSlug) is not { OwnChapters: true }) { return [.. lessons.Chunk(size)]; }

        var (region, deeper) = Split(trackSlug, lessons, slug);
        return [.. region.Chunk(size), .. deeper.Chunk(size)];
    }

    /// <summary>A track's lessons, in order, split into the region itself and its deeper map (empty if none).</summary>
    public static (IReadOnlyList<T> Region, IReadOnlyList<T> Deeper) Split<T>(string trackSlug, IReadOnlyList<T> lessons, Func<T, string> slug)
    {
        var first = For(trackSlug)?.FirstLesson;
        var at = lessons.TakeWhile(l => slug(l) != first).Count();
        return ([.. lessons.Take(at)], [.. lessons.Skip(at)]);
    }
}
