using CodeQuest.Core.Phone;

namespace CodeQuest.Mobile.Services;

/// <summary>
/// Where a link or a notification tap asks to go. It waits here until the page can take it, which on a cold
/// start is after iOS has handed it over. Static because iOS creates its delegates, not dependency injection.
/// </summary>
public static class AppLinks
{
    private static string? pending;

    public static event Action? Arrived;

    /// <summary>The route that arrived last, taken or not. The self-test reads it.</summary>
    public static string? Last { get; private set; }

    public static void Open(string? route)
    {
        if (!AppLink.IsLocal(route)) { return; }
        pending = route;
        Last = route;
        Arrived?.Invoke();
    }

    public static string? Take() => Interlocked.Exchange(ref pending, null);
}
