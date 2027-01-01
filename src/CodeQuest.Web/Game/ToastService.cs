using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Localization;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Web.Game;

public enum ToastKind
{
    Reward,
    LevelUp,
    Streak,
    Achievement,
    Loot,
    Find,
    Error,
}

public sealed record Toast(Guid Id, ToastKind Kind, string Title, string Message, string Icon, Rarity? Rarity = null)
{
    /// <summary>The XP of a reward that pays nothing else, so several can be added together. Zero for every other toast.</summary>
    public int PlainXp { get; init; }
}

/// <summary>Turns game events into short-lived notifications for the current circuit.</summary>
public sealed class ToastService
{
    public const int MaxVisible = 3;

    private readonly List<Toast> toasts = [];

    /// <summary>The toasts to show now. Later ones wait until one of these is dismissed.</summary>
    public IReadOnlyList<Toast> Toasts => [.. toasts.Take(MaxVisible)];

    public event Action? Changed;

    public void Show(GameOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        foreach (var gameEvent in outcome.Events)
        {
            if (ToToast(gameEvent) is { } toast)
            {
                Add(toast);
            }
        }

        Changed?.Invoke();
    }

    /// <summary>
    /// Adds a toast, or adds its XP to a plain XP toast that is still there. The sum gets a new id, so it stays
    /// up for a full lifetime of its own.
    /// </summary>
    private void Add(Toast toast)
    {
        var index = toast.PlainXp > 0 ? toasts.FindIndex(t => t.PlainXp > 0) : -1;
        if (index < 0)
        {
            toasts.Add(toast);
            return;
        }

        var earlier = toasts[index];
        var xp = earlier.PlainXp + toast.PlainXp;
        toasts[index] = toast with
        {
            Title = Rewards(xp, 0, 0),
            Message = earlier.Message == toast.Message ? toast.Message : "", // one reason would not explain the whole sum
            PlainXp = xp,
        };
    }

    public void Error(string message)
    {
        toasts.Add(new Toast(Guid.NewGuid(), ToastKind.Error, T("Not so fast"), message, "close"));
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
        RewardGained r => new Toast(Guid.NewGuid(), ToastKind.Reward, Rewards(r.Xp, r.Gold, r.Gems), r.Reason, r.Gems > 0 && r.Xp == 0 ? "gem" : "star") { PlainXp = r.Gold == 0 && r.Gems == 0 ? r.Xp : 0 },
        StreakSaved f => new Toast(Guid.NewGuid(), ToastKind.Streak, T("Streak saved"), f.FreezesUsed == 1 ? T("A streak freeze covered the day you missed. {0} left.", f.FreezesLeft) : T("{0} streak freezes covered the days you missed. {1} left.", f.FreezesUsed, f.FreezesLeft), "flame"),
        LeveledUp l => new Toast(Guid.NewGuid(), ToastKind.LevelUp, T("Level {0}!", l.Level), LevelUpMessage(l), "crown"),
        StreakExtended s => new Toast(Guid.NewGuid(), ToastKind.Streak, T(s.Days == 1 ? "1-day streak" : "{0}-day streak", s.Days), T("See you tomorrow."), "flame"),
        AchievementUnlocked a => new Toast(Guid.NewGuid(), ToastKind.Achievement, T("Achievement: {0}", a.Name), a.Description, a.Icon, a.Rarity),
        LootDropped d => new Toast(Guid.NewGuid(), ToastKind.Loot, T(d.Kind == ItemKind.Title ? "New title: {0}" : "New frame: {0}", d.Name), T("{0} · find it in the Armory", T(d.Rarity)), "gem", d.Rarity),
        ThingFound f => new Toast(Guid.NewGuid(), ToastKind.Find, T("You found: {0}", f.Name), f.Text, $"thing-{f.Thing}"),
        SecretRoomFound s => new Toast(Guid.NewGuid(), ToastKind.Find, T("The planks came down"), T("There is a secret room in {0}. It's on the map.", s.Region), "star"),
        _ => null,
    };

    internal static string Rewards(int xp, int gold, int gems) => string.Join(" · ", new[]
    {
        xp > 0 ? $"+{xp} XP" : null,
        gold > 0 ? T("+{0} gold", gold) : null,
        gems > 0 ? T(gems == 1 ? "+{0} gem" : "+{0} gems", gems) : null,
    }.Where(part => part is not null));

    private static bool StartsWithVowel(string text) => text.Length > 0 && "AEIOU".Contains(char.ToUpperInvariant(text[0]), StringComparison.Ordinal);

    /// <summary>Announces a new rank only when the level-up actually reached one.</summary>
    private static string LevelUpMessage(LeveledUp l) =>
        l.Level > 1 && CodeQuest.Core.Progression.LevelCalculator.TitleFor(l.Level - 1) == l.Title
            ? T("Same rank, bigger number.")
            : T(StartsWithVowel(l.Title) ? "You are now an {0}." : "You are now a {0}.", l.Title);
}
