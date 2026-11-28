using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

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

    [Fact]
    public async Task Dashboard_api_returns_the_snapshot()
    {
        using var client = factory.CreateClient();

        var json = await client.GetFromJsonAsync<JsonElement>(new Uri("/api/dashboard", UriKind.Relative), Ct);

        Assert.Equal("Test Hero", json.GetProperty("displayName").GetString());
        Assert.Equal(650, json.GetProperty("totalXp").GetInt32());
        Assert.Equal(4, json.GetProperty("level").GetProperty("level").GetInt32());
        Assert.Equal("Safe", json.GetProperty("streak").GetProperty("state").GetString());
        Assert.Equal("Intermediate", json.GetProperty("recommendedNext").GetProperty("difficulty").GetString());
    }

    [Fact]
    public async Task Tracks_api_lists_all_four_tracks()
    {
        using var client = factory.CreateClient();

        var json = await client.GetFromJsonAsync<JsonElement>(new Uri("/api/tracks", UriKind.Relative), Ct);

        Assert.Equal(
            ["python", "csharp", "blazor", "rest-apis"],
            json.EnumerateArray().Select(t => t.GetProperty("progress").GetProperty("slug").GetString()));
    }

    [Theory]
    [InlineData("/", "Recommended next")]
    [InlineData("/learn", "Choose your path")]
    [InlineData("/skill-trees", "Map your mastery")]
    [InlineData("/quests", "Daily quests")]
    [InlineData("/playground", "Unlocks in Phase 4")]
    [InlineData("/projects", "Unlocks in Phase 5")]
    [InlineData("/achievements", "Unlocks in Phase 2")]
    [InlineData("/profile", "Skill levels")]
    [InlineData("/settings", "Unlocks in Phase 2")]
    public async Task Every_nav_page_renders(string path, string expectedText)
    {
        using var client = factory.CreateClient();

        var html = await client.GetStringAsync(new Uri(path, UriKind.Relative), Ct);

        Assert.Contains(expectedText, html, StringComparison.Ordinal);
        Assert.Contains("Coding Playground", html, StringComparison.Ordinal); // navigation is present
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
}
