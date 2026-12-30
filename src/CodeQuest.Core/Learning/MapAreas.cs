namespace CodeQuest.Core.Learning;

/// <summary>A second, deeper map in a region. It starts at <paramref name="FirstLesson"/> and runs to the track's last lesson.</summary>
public sealed record MapArea(string TrackSlug, string Name, string Lore, string FirstLesson);

public static class MapAreas
{
    public static IReadOnlyList<MapArea> Deep { get; } =
    [
        new("python", "The Deep Woods", "Python you can put off for a while. It starts with generators.", "iterators-and-generators"),
        new("csharp", "The High Keep", "The Citadel's upper floor. It starts with interfaces.", "interfaces-and-polymorphism"),
        new("blazor", "The Master Foundry", "For components that have to remember things and still render fast.", "component-lifecycle"),
        new("rest-apis", "The Far Frontier", "Past the gates, clients retry. Some of them retry a lot.", "controllers"),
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
