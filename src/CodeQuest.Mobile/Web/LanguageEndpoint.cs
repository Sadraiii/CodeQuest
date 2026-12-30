// The linked LanguageSwitch.razor builds its links with the web app's LanguageEndpoint. On the phone the same
// address is a page (Shell/LanguagePage.razor) instead of a server endpoint.
namespace CodeQuest.Web.Endpoints;

internal static class LanguageEndpoint
{
    public static string Url(string language, string returnUrl) =>
        $"/language/{language}?returnUrl={Uri.EscapeDataString(returnUrl)}";
}
