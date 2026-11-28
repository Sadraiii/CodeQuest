using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

/// <param name="Attribute">The character-sheet attribute this class's home track trains.</param>
public sealed record HeroClassInfo(
    HeroClass Class, string Name, string Tagline, string HomeTrackSlug, string Attribute, string Icon, string Color);

/// <summary>The four playable classes. Each one has a home track where it earns bonus XP.</summary>
public static class HeroClasses
{
    /// <summary>Extra XP (as a fraction) for lessons and bosses in the class's home track.</summary>
    public const double HomeTrackBonus = 0.10;

    public static IReadOnlyList<HeroClassInfo> All { get; } =
    [
        new(HeroClass.CodeMage, "Code Mage", "Bends logic to their will with clean, readable spells.", "python", "Arcana", "wand", "#facc15"),
        new(HeroClass.SharpKnight, "Sharp Knight", "A disciplined warrior armed with strong types.", "csharp", "Might", "sword", "#a78bfa"),
        new(HeroClass.WebWeaver, "Web Weaver", "Forges living interfaces from components.", "blazor", "Craft", "hammer", "#f472b6"),
        new(HeroClass.ApiRanger, "API Ranger", "Scouts the roads between systems and keeps them safe.", "rest-apis", "Agility", "target", "#34d399"),
    ];

    public static HeroClassInfo Get(HeroClass heroClass) =>
        All.FirstOrDefault(c => c.Class == heroClass)
        ?? throw new ArgumentOutOfRangeException(nameof(heroClass), heroClass, "Not a playable class.");

    public static HeroClassInfo ForTrack(string trackSlug) => All.First(c => c.HomeTrackSlug == trackSlug);

    public static bool IsHomeTrack(HeroClass heroClass, string trackSlug) =>
        heroClass != HeroClass.None && Get(heroClass).HomeTrackSlug == trackSlug;
}
