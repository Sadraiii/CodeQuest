using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

/// <summary>Something worth celebrating. The UI turns each event into a toast.</summary>
public abstract record GameEvent;

public sealed record RewardGained(int Xp, int Gold, string Reason, int Gems = 0) : GameEvent;
public sealed record StreakSaved(int FreezesUsed, int FreezesLeft) : GameEvent;
public sealed record LeveledUp(int Level, string Title) : GameEvent;
public sealed record StreakExtended(int Days) : GameEvent;
public sealed record AchievementUnlocked(string Name, string Description, string Icon, Rarity Rarity) : GameEvent;
public sealed record LootDropped(string Name, ItemKind Kind, Rarity Rarity) : GameEvent;

/// <param name="Thing">The slug of its drawing.</param>
public sealed record ThingFound(string Name, string Text, string Thing) : GameEvent;
public sealed record SecretRoomFound(string Region) : GameEvent;

/// <summary>The events produced by one player action, in the order they happened.</summary>
public sealed class GameOutcome
{
    private readonly List<GameEvent> events = [];

    public IReadOnlyList<GameEvent> Events => events;

    public void Add(GameEvent gameEvent) => events.Add(gameEvent);

    public static GameOutcome Empty { get; } = new();
}
