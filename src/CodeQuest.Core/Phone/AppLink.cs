namespace CodeQuest.Core.Phone;

/// <summary>
/// <c>codequest://open?route=/review</c>. Any app or web page can open such a link, so only a path inside
/// this app is accepted.
/// </summary>
public static class AppLink
{
    public static string? Route(string? url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != "codequest" || uri.Host != "open")
        {
            return null;
        }

        var value = uri.Query.TrimStart('?').Split('&').FirstOrDefault(p => p.StartsWith("route=", StringComparison.Ordinal));
        var route = value is null ? null : Uri.UnescapeDataString(value["route=".Length..]);
        return IsLocal(route) ? route : null;
    }

    /// <summary>
    /// One leading slash: "//host" names another site. Backslashes count as slashes to a browser, and it
    /// drops tabs and line breaks, so neither is allowed anywhere.
    /// </summary>
    public static bool IsLocal(string? route) =>
        route is ['/', ..] && route is not ['/', '/', ..] && !route.Any(c => c == '\\' || char.IsControl(c));
}
