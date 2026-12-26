using CodeQuest.Core.Localization;
using Microsoft.AspNetCore.Localization;

namespace CodeQuest.Web.Endpoints;

/// <summary>
/// Switches language: <c>/language/da?returnUrl=/learn</c> saves the choice in a cookie and goes back.
/// It has to be a full page load, because a Blazor circuit keeps the culture it started with.
/// </summary>
public static class LanguageEndpoint
{
    public static string Url(string language, string returnUrl) =>
        $"/language/{language}?returnUrl={Uri.EscapeDataString(returnUrl)}";

    public static IEndpointRouteBuilder MapLanguageSwitch(this IEndpointRouteBuilder app)
    {
        app.MapGet("/language/{code}", (string code, string? returnUrl, HttpContext context) =>
        {
            if (!Lang.Supported.Any(l => l.Code == code))
            {
                return Results.NotFound();
            }

            context.Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(code)),
                new CookieOptions { MaxAge = TimeSpan.FromDays(365), IsEssential = true, SameSite = SameSiteMode.Lax, HttpOnly = true });

            return Results.LocalRedirect(IsLocal(returnUrl) ? returnUrl! : "/");
        }).ExcludeFromDescription();

        return app;
    }

    /// <summary>Only paths on this site: "//host" and "/\host" would leave it.</summary>
    private static bool IsLocal(string? url) =>
        url is ['/', ..] && url is not ['/', '/' or '\\', ..] && !url.Any(char.IsControl);
}
