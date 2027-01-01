using CodeQuest.Core.Entities;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Core.Game;

/// <param name="Attribute">The character-sheet attribute this class's home track trains.</param>
public sealed record HeroClassInfo(
    HeroClass Class, string Name, string Tagline, string HomeTrackSlug, string Attribute, string Icon, string Color);

/// <summary>The four playable classes. Each one has a home track where it earns bonus XP.</summary>
public static class HeroClasses
{
    /// <summary>Extra XP (as a fraction) for lessons and bosses in the class's home track.</summary>
    public const double HomeTrackBonus = 0.10;

    private static readonly HeroClassInfo[] Classes =
    [
        new(HeroClass.CodeMage, "Code Mage", "Writes readable Python and calls it magic.", "python", "Arcana", "wand", "var(--python)"),
        new(HeroClass.SharpKnight, "Sharp Knight", "Will not go into battle until it compiles.", "csharp", "Might", "sword", "var(--csharp)"),
        new(HeroClass.WebWeaver, "Web Weaver", "Builds pages out of components.", "blazor", "Craft", "hammer", "var(--blazor)"),
        new(HeroClass.ApiRanger, "API Ranger", "Carries requests between servers and checks the status code on the way back.", "rest-apis", "Agility", "target", "var(--rest-apis)"),
    ];

    /// <summary>All classes, with their text in the current language.</summary>
    public static IReadOnlyList<HeroClassInfo> All =>
        [.. Classes.Select(c => c with { Name = T(c.Name), Tagline = T(c.Tagline), Attribute = T(c.Attribute) })];

    public static HeroClassInfo Get(HeroClass heroClass) =>
        All.FirstOrDefault(c => c.Class == heroClass)
        ?? throw new ArgumentOutOfRangeException(nameof(heroClass), heroClass, "Not a playable class.");

    /// <summary>Attributes trained by tracks that no class calls home.</summary>
    private static readonly Dictionary<string, string> OpenAttributes = new() { ["cybersecurity"] = "Vigilance", ["machine-learning"] = "Insight", ["algorithms"] = "Logic", ["architecture"] = "Design", ["sql"] = "Precision", ["networking"] = "Reach", ["git-docker-cloud"] = "Steadiness", ["javascript"] = "Spark", ["html-css"] = "Style", ["react"] = "Reflex" };

    /// <summary>The class at home in a track, or null when no class is.</summary>
    public static HeroClassInfo? ForTrack(string trackSlug) => All.FirstOrDefault(c => c.HomeTrackSlug == trackSlug);

    /// <summary>The character-sheet attribute a track trains.</summary>
    public static string AttributeFor(string trackSlug) => ForTrack(trackSlug)?.Attribute ?? T(OpenAttributes[trackSlug]);

    public static bool IsHomeTrack(HeroClass heroClass, string trackSlug) =>
        heroClass != HeroClass.None && Get(heroClass).HomeTrackSlug == trackSlug;
}
