namespace CodeQuest.Core.Learning;

/// <summary>A second, deeper map in a region. It starts at <paramref name="FirstLesson"/> and runs to the track's last lesson.</summary>
public sealed record MapArea(string TrackSlug, string Name, string Lore, string FirstLesson);

public static class MapAreas
{
    public static IReadOnlyList<MapArea> Deep { get; } =
    [
        new("python", "The Deep Woods", "Older trees, longer roots. Python's deeper machinery lives here.", "iterators-and-generators"),
        new("csharp", "The High Keep", "The Citadel's upper floors, where types bend without breaking.", "interfaces-and-polymorphism"),
        new("blazor", "The Master Foundry", "Where seasoned smiths shape state, lifecycles and speed.", "component-lifecycle"),
        new("rest-apis", "The Far Frontier", "Past the gates, where APIs must survive real traffic.", "controllers"),
    ];

    public static MapArea? For(string trackSlug) => Deep.FirstOrDefault(a => a.TrackSlug == trackSlug);

    /// <summary>A track's lessons, in order, split into the region itself and its deeper map (empty if none).</summary>
    public static (IReadOnlyList<T> Region, IReadOnlyList<T> Deeper) Split<T>(string trackSlug, IReadOnlyList<T> lessons, Func<T, string> slug)
    {
        var first = For(trackSlug)?.FirstLesson;
        var at = lessons.TakeWhile(l => slug(l) != first).Count();
        return ([.. lessons.Take(at)], [.. lessons.Skip(at)]);
    }
}
