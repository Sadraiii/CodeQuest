using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Tests.TestSupport;

namespace CodeQuest.Tests.Infrastructure;

public sealed class CodeLibraryTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<TestDatabase> NewHeroAsync()
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, TimeProvider.System);
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        return db;
    }

    [Fact]
    public async Task A_draft_is_kept_replaced_and_forgotten()
    {
        await using var db = await NewHeroAsync();
        var library = db.Get<ICodeLibraryService>();

        Assert.Null(await library.GetDraftAsync("scratch-python", Ct));
        await library.SaveDraftAsync("scratch-python", "print(1)", Ct);
        await library.SaveDraftAsync("scratch-python", "print(2)", Ct);
        var draft = await library.GetDraftAsync("scratch-python", Ct);
        Assert.Equal("print(2)", draft!.Content);
        Assert.Equal(DateTimeKind.Utc, draft.SavedAtUtc.Kind);

        await library.DeleteDraftAsync("scratch-python", Ct);
        Assert.Null(await library.GetDraftAsync("scratch-python", Ct));
    }

    [Fact]
    public async Task A_draft_from_the_browser_never_replaces_a_saved_one()
    {
        await using var db = await NewHeroAsync();
        var library = db.Get<ICodeLibraryService>();

        await library.ImportDraftAsync("challenge-a", "old", Ct);
        await library.SaveDraftAsync("challenge-b", "new", Ct);
        await library.ImportDraftAsync("challenge-b", "old", Ct);

        Assert.Equal("old", (await library.GetDraftAsync("challenge-a", Ct))!.Content);
        Assert.Equal("new", (await library.GetDraftAsync("challenge-b", Ct))!.Content);
    }

    [Fact]
    public async Task Snippets_are_per_language_replaced_by_name_and_deleted()
    {
        await using var db = await NewHeroAsync();
        var library = db.Get<ICodeLibraryService>();

        Assert.True(await library.SaveSnippetAsync("loop", CodeLanguage.Python, "one", Ct));
        Assert.True(await library.SaveSnippetAsync(" loop ", CodeLanguage.Python, "two", Ct));
        Assert.True(await library.SaveSnippetAsync("loop", CodeLanguage.CSharp, "three", Ct));

        var python = Assert.Single(await library.GetSnippetsAsync(CodeLanguage.Python, Ct));
        Assert.Equal(("loop", "two"), (python.Name, python.Code));

        await library.DeleteSnippetAsync(python.Id, Ct);
        Assert.Empty(await library.GetSnippetsAsync(CodeLanguage.Python, Ct));
        Assert.Single(await library.GetSnippetsAsync(CodeLanguage.CSharp, Ct));
    }

    [Fact]
    public async Task There_is_a_limit_to_how_many_snippets_and_how_long()
    {
        await using var db = await NewHeroAsync();
        var library = db.Get<ICodeLibraryService>();

        Assert.False(await library.SaveSnippetAsync("long", CodeLanguage.Python, new string('x', ICodeLibraryService.MaxCodeLength + 1), Ct));
        for (var i = 0; i < ICodeLibraryService.MaxSnippets; i++)
        {
            Assert.True(await library.SaveSnippetAsync($"n{i}", CodeLanguage.Python, "x", Ct));
        }

        Assert.False(await library.SaveSnippetAsync("one more", CodeLanguage.Python, "x", Ct));
        Assert.True(await library.SaveSnippetAsync("n0", CodeLanguage.Python, "still replaceable", Ct));
    }

    [Fact]
    public async Task Resetting_progress_leaves_the_learners_own_code()
    {
        await using var db = await NewHeroAsync();
        var library = db.Get<ICodeLibraryService>();
        await library.SaveDraftAsync("scratch-python", "mine", Ct);
        await library.SaveSnippetAsync("keep", CodeLanguage.Python, "mine", Ct);

        Assert.True((await db.Get<IHeroService>().ResetProgressAsync(Ct)).Success);

        Assert.NotNull(await library.GetDraftAsync("scratch-python", Ct));
        Assert.Single(await library.GetSnippetsAsync(CodeLanguage.Python, Ct));
    }
}
