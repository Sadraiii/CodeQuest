using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Bunit;
using TestContext = Xunit.TestContext;
using CodeQuest.Web.Components.Pages;
using CodeQuest.Web.Game;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Tests.Web;

public class AppEndpointTests(CodeQuestAppFactory factory) : IClassFixture<CodeQuestAppFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Uses_the_configured_database_file()
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync(new Uri("/health", UriKind.Relative), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(File.Exists(factory.DatabasePath));
    }

    [Theory]
    [InlineData("localhost", HttpStatusCode.OK)]
    [InlineData("127.0.0.1", HttpStatusCode.OK)]
    [InlineData("[::1]", HttpStatusCode.OK)]
    [InlineData("evil.example", HttpStatusCode.BadRequest)]
    public async Task Only_answers_to_this_computers_names(string host, HttpStatusCode expected)
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        request.Headers.Host = host;

        using var response = await client.SendAsync(request, Ct);

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Dashboard_api_returns_the_snapshot()
    {
        using var client = factory.CreateClient();

        var json = await client.GetFromJsonAsync<JsonElement>(new Uri("/api/dashboard", UriKind.Relative), Ct);

        var hero = json.GetProperty("hero");
        Assert.Equal("Test Hero", hero.GetProperty("name").GetString());
        Assert.Equal("CodeMage", hero.GetProperty("class").GetString());
        Assert.Equal("Safe", hero.GetProperty("streak").GetProperty("state").GetString());
        Assert.Equal("Intermediate", json.GetProperty("recommendedNext").GetProperty("difficulty").GetString());
    }

    [Fact]
    public async Task Tracks_api_lists_every_track()
    {
        using var client = factory.CreateClient();

        var json = await client.GetFromJsonAsync<JsonElement>(new Uri("/api/tracks", UriKind.Relative), Ct);

        Assert.Equal(
            ["python", "csharp", "blazor", "rest-apis", "cybersecurity", "machine-learning", "algorithms", "architecture", "networking", "sql", "git-docker-cloud", "javascript", "html-css", "react"],
            json.EnumerateArray().Select(t => t.GetProperty("progress").GetProperty("slug").GetString()));
    }

    [Theory]
    [InlineData("/api/hero")]
    [InlineData("/api/quests")]
    [InlineData("/api/bosses")]
    [InlineData("/api/achievements")]
    [InlineData("/api/armory")]
    [InlineData("/api/review")]
    [InlineData("/api/challenges")]
    [InlineData("/api/lessons/python/hello-python")]
    public async Task Game_api_endpoints_return_json(string path)
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(new Uri(path, UriKind.Relative), Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("/", "All paths")]
    [InlineData("/learn", "lessons cleared")]
    [InlineData("/learn/python/dictionaries-and-sets", "Safe lookups and looping")]
    [InlineData("/learn/python/hello-python", "Your first program")]
    [InlineData("/review", "Your deck")]
    [InlineData("/skill-trees", "The Indentation Hydra")]
    [InlineData("/quests", "Into the Serpent Woods")]
    [InlineData("/bosses", "The Null Reference Wraith")]
    [InlineData("/bosses/null-reference-wraith", "Round 1")]
    [InlineData("/playground", "Forge challenges")]
    [InlineData("/playground/fizzbuzz-drill", "FizzBuzz Drill")]
    [InlineData("/playground/fix-gold-total", "Bug hunt: Gold total")]
    [InlineData("/league", "Weekly league")]
    [InlineData("/certificates", "Certificates")]
    [InlineData("/certificates/python", "earned yet")]
    [InlineData("/projects", "Still under construction")]
    [InlineData("/character", "Arcana")]
    [InlineData("/profile", "Arcana")]
    [InlineData("/armory", "Hydra Tamer")]
    [InlineData("/achievements", "First Steps")]
    [InlineData("/settings", "Start over")]
    public async Task Every_nav_page_renders(string path, string expectedText)
    {
        using var client = factory.CreateClient();

        var html = await client.GetStringAsync(new Uri(path, UriKind.Relative), Ct);

        Assert.Contains(expectedText, html, StringComparison.Ordinal);
        Assert.Contains("<nav class=\"tabs\"", html, StringComparison.Ordinal); // navigation is present
    }

    [Fact]
    public async Task Armory_asks_before_it_takes_gold()
    {
        await using var context = new BunitContext();
        using var scope = factory.Services.CreateScope();
        context.Services.AddFallbackServiceProvider(scope.ServiceProvider);
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var player = scope.ServiceProvider.GetRequiredService<PlayerState>();
        await player.RefreshAsync();
        var gold = player.Hero!.Gold;
        var page = context.Render<Armory>();
        var buy = page.WaitForElement(".good-action button:not(:disabled)[aria-label^='Buy']");

        await buy.ClickAsync(new());
        Assert.Equal(gold, player.Hero!.Gold);

        await page.Find(".good .btn-primary").ClickAsync(new());
        Assert.True(player.Hero!.Gold < gold);
    }

    [Fact]
    public async Task Leaving_a_fight_asks_first_once_a_round_is_played()
    {
        await using var context = new BunitContext();
        using var scope = factory.Services.CreateScope();
        context.Services.AddFallbackServiceProvider(scope.ServiceProvider);
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        await scope.ServiceProvider.GetRequiredService<PlayerState>().RefreshAsync();
        var navigation = context.Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("/bosses/null-reference-wraith");
        var page = context.Render<Battle>(p => p.Add(b => b.Slug, "null-reference-wraith"));

        await page.WaitForElement(".option").ClickAsync(new());
        await page.InvokeAsync(() => navigation.NavigateTo("/quests"));
        Assert.EndsWith("/bosses/null-reference-wraith", navigation.Uri, StringComparison.Ordinal);
        Assert.Contains(context.JSInterop.Invocations, i => i.Identifier == "player.ask");

        await page.Find(".ask-leave .btn-ghost").ClickAsync(new());
        Assert.EndsWith("/quests", navigation.Uri, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Unknown_page_shows_friendly_not_found()
    {
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(new Uri("/no-such-page", UriKind.Relative), Ct);
        var html = await response.Content.ReadAsStringAsync(Ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("on the map", html, StringComparison.Ordinal);
    }

    /// <summary>With the base address "/", a bare "#main" would leave the page for the dashboard.</summary>
    [Theory]
    [InlineData("/settings", "/settings#main")]
    [InlineData("/learn/python/hello-python", "/learn/python/hello-python#main")]
    [InlineData("/", "/#main")]
    public async Task Skip_link_stays_on_the_page(string page, string target)
    {
        using var client = factory.CreateClient();

        Assert.Contains($"class=\"skip-link\" href=\"{target}\"", await client.GetStringAsync(page, TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }
}
