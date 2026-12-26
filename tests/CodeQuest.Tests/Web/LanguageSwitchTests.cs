using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CodeQuest.Tests.Web;

public sealed class LanguageSwitchTests(CodeQuestAppFactory factory) : IClassFixture<CodeQuestAppFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Choosing_Danish_is_remembered_on_the_next_page()
    {
        using var client = factory.CreateClient();
        Assert.Contains("<html lang=\"en\"", await client.GetStringAsync("/settings", Ct), StringComparison.Ordinal);

        // Follows the redirect with the cookie it was given.
        Assert.Contains("<html lang=\"da\"", await client.GetStringAsync("/language/da?returnUrl=/settings", Ct), StringComparison.Ordinal);
        Assert.Contains("<html lang=\"da\"", await client.GetStringAsync("/learn", Ct), StringComparison.Ordinal);

        Assert.Contains("<html lang=\"en\"", await client.GetStringAsync("/language/en?returnUrl=/settings", Ct), StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_Danish_browser_gets_Danish_without_choosing()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("Accept-Language", "da-DK,da;q=0.9,en;q=0.8");

        Assert.Contains("<html lang=\"da\"", await client.GetStringAsync("/settings", Ct), StringComparison.Ordinal);
    }

    /// <summary>Enhanced navigation would keep the page's circuit, which still renders in the old language.</summary>
    [Fact]
    public async Task Language_links_reload_the_whole_page()
    {
        using var client = factory.CreateClient();
        var links = (await client.GetStringAsync("/settings", Ct)).Split("<a ").Where(a => a.Contains("/language/", StringComparison.Ordinal)).ToList();

        Assert.NotEmpty(links);
        Assert.All(links, link => Assert.Contains("data-enhance-nav=\"false\"", link[..link.IndexOf('>', StringComparison.Ordinal)], StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("/learn/python/loops?x=1", "/learn/python/loops?x=1")]
    [InlineData("https://example.com", "/")]
    [InlineData("//example.com", "/")]
    [InlineData("/\\example.com", "/")]
    [InlineData("", "/")]
    public async Task Switching_only_returns_to_pages_on_this_site(string returnUrl, string expected)
    {
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        using var response = await client.GetAsync($"/language/da?returnUrl={Uri.EscapeDataString(returnUrl)}", Ct);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(expected, response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task An_unknown_language_is_not_found()
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/language/xx", Ct);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
