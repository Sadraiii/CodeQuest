using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Game;

namespace CodeQuest.Web.Game;

/// <summary>
/// The hero as the current circuit sees it. The layout (top bar, sidebar) renders from this, and
/// pages call <see cref="ApplyAsync"/> after an action so the numbers update and toasts appear.
/// </summary>
public sealed class PlayerState(IHeroService heroes, ToastService toasts)
{
    public HeroView? Hero { get; private set; }

    public event Action? Changed;

    public async Task RefreshAsync()
    {
        Hero = await heroes.GetHeroAsync();
        Changed?.Invoke();
    }

    /// <summary>Shows what happened and reloads the hero.</summary>
    public async Task ApplyAsync(GameOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(outcome);
        toasts.Show(outcome);
        await RefreshAsync();
    }
}
