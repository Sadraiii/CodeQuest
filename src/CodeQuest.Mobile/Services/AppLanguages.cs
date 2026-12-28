using System.Globalization;
using CodeQuest.Core.Localization;

namespace CodeQuest.Mobile.Services;

/// <summary>
/// The web app sets the culture per request from a cookie. The phone has one user, so the choice is the
/// default culture of the whole process. Nothing may assign CultureInfo.CurrentCulture, which would win over it.
/// </summary>
public static class AppLanguages
{
    public static bool IsSupported(string? code) => Lang.Supported.Any(l => l.Code == code);

    /// <summary>The saved choice, else the phone's language, else English.</summary>
    public static string Choose(string? saved, string? device) =>
        IsSupported(saved) ? saved!
        : device?.Split('-', '_')[0] is { } code && IsSupported(code) ? code
        : Lang.English;

    public static void Apply(string code)
    {
        var culture = CultureInfo.GetCultureInfo(code);
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }
}
