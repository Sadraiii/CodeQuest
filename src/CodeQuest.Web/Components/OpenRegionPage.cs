using CodeQuest.Core.Tracks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace CodeQuest.Web.Components;

/// <summary>
/// A page with every region folded except one. The open one is in the address ("/learn#csharp"), so links can point
/// at a region, and going back to the page finds it open.
/// </summary>
public abstract class OpenRegionPage : ComponentBase, IDisposable
{
    [Inject] protected NavigationManager Navigation { get; set; } = default!;

    /// <summary>The open region's track, or null when all are folded.</summary>
    protected string? OpenRegion { get; private set; }

    private IReadOnlyList<TrackDetail> regions = [];
    private string? goTo;

    /// <summary>Call once the tracks are loaded.</summary>
    /// <param name="fallback">The region to open when the address names none.</param>
    protected void StartRegions(IReadOnlyList<TrackDetail> tracks, string? fallback)
    {
        regions = tracks;
        OpenRegion = InAddress() ?? fallback;
        Navigation.LocationChanged += OnLocationChanged;
    }

    protected void ToggleRegion(string slug)
    {
        var open = OpenRegion != slug;
        OpenRegion = open ? slug : null;
        // Replaces the entry in the history: Back should leave the page, not fold the regions one by one.
        Navigation.NavigateTo(Navigation.Uri.Split('#')[0] + (open ? $"#{slug}" : ""), replace: true);
    }

    /// <summary>Opens a region and goes down to it.</summary>
    protected void ShowRegion(string slug)
    {
        OpenRegion = slug;
        goTo = slug;
    }

    protected override void OnAfterRender(bool firstRender)
    {
        // Not before: the browser scrolls at once, and the page has its new height only now.
        if (goTo is { } slug)
        {
            goTo = null;
            Navigation.NavigateTo(Navigation.Uri.Split('#')[0] + $"#{slug}");
        }
    }

    private string? InAddress()
    {
        var fragment = Navigation.Uri.Split('#') is [_, var f, ..] ? f : "";
        return regions.FirstOrDefault(t => t.Progress.Slug == fragment)?.Progress.Slug;
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs e) => _ = InvokeAsync(() =>
    {
        if (InAddress() is { } slug && slug != OpenRegion)
        {
            OpenRegion = slug;
            StateHasChanged();
        }
    });

    public virtual void Dispose()
    {
        Navigation.LocationChanged -= OnLocationChanged;
        GC.SuppressFinalize(this);
    }
}
