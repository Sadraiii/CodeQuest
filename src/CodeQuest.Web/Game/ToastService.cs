using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;

namespace CodeQuest.Web.Game;

public enum ToastKind
{
    Reward,
    LevelUp,
    Streak,
    Achievement,
    Loot,
    Error,
}

public sealed record Toast(Guid Id, ToastKind Kind, string Title, string Message, string Icon, Rarity? Rarity = null);

/// <summary>Turns game events into short-lived notifications for the current circuit.</summary>
public sealed class ToastService
{
    private readonly List<Toast> toasts = [];

    public IReadOnlyList<Toast> Toasts => toasts;

    public event Action? Changed;

    public void Show(GameOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        foreach (var gameEvent in outcome.Events)
        {
            if (ToToast(gameEvent) is { } toast)
            {
                toasts.Add(toast);
            }
        }

        Changed?.Invoke();
    }

    public void Error(string message)
    {
        toasts.Add(new Toast(Guid.NewGuid(), ToastKind.Error, "Not so fast", message, "close"));
        Changed?.Invoke();
    }

    public void Dismiss(Guid id)
    {
        if (toasts.RemoveAll(t => t.Id == id) > 0)
        {
            Changed?.Invoke();
        }
    }

    internal static Toast? ToToast(GameEvent gameEvent) => gameEvent switch
    {
        RewardGained r => new Toast(Guid.NewGuid(), ToastKind.Reward, Rewards(r.Xp, r.Gold, r.Gems), r.Reason, r.Gems > 0 && r.Xp == 0 ? "gem" : "star"),
        StreakSaved f => new Toast(Guid.NewGuid(), ToastKind.Streak, "Streak saved", $"{(f.FreezesUsed == 1 ? "A streak freeze covered the day" : $"{f.FreezesUsed} streak freezes covered the days")} you missed. {f.FreezesLeft} left.", "flame"),
        LeveledUp l => new Toast(Guid.NewGuid(), ToastKind.LevelUp, $"Level {l.Level}!", LevelUpMessage(l), "crown"),
        StreakExtended s => new Toast(Guid.NewGuid(), ToastKind.Streak, $"{s.Days}-day streak", "Your flame burns brighter.", "flame"),
        AchievementUnlocked a => new Toast(Guid.NewGuid(), ToastKind.Achievement, $"Achievement: {a.Name}", a.Description, a.Icon, a.Rarity),
        LootDropped d => new Toast(Guid.NewGuid(), ToastKind.Loot, $"New {d.Kind.ToString().ToLowerInvariant()}: {d.Name}", $"{d.Rarity} · find it in the Armory", "gem", d.Rarity),
        _ => null,
    };

    internal static string Rewards(int xp, int gold, int gems) => string.Join(" · ", new[]
    {
        xp > 0 ? $"+{xp} XP" : null,
        gold > 0 ? $"+{gold} gold" : null,
        gems > 0 ? $"+{gems} {(gems == 1 ? "gem" : "gems")}" : null,
    }.Where(part => part is not null));

    private static bool StartsWithVowel(string text) => text.Length > 0 && "AEIOU".Contains(char.ToUpperInvariant(text[0]), StringComparison.Ordinal);

    /// <summary>Announces a new rank only when the level-up actually reached one.</summary>
    private static string LevelUpMessage(LeveledUp l) =>
        l.Level > 1 && CodeQuest.Core.Progression.LevelCalculator.TitleFor(l.Level - 1) == l.Title
            ? "Your power grows."
            : $"You are now a{(StartsWithVowel(l.Title) ? "n" : "")} {l.Title}.";
}
