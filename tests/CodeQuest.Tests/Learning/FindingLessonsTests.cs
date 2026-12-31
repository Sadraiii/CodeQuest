using CodeQuest.Core.Game;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Learning;
using CodeQuest.Core.Tracks;
using CodeQuest.Tests.TestSupport;

namespace CodeQuest.Tests.Learning;

public class FindingLessonsTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 31, 15, 0, 0, TimeSpan.Zero);

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<TestDatabase> NewHeroAsync()
    {
        var db = await TestDatabase.CreateAsync(demoProgress: false, new FixedTimeProvider(Start));
        Assert.True((await db.Get<IHeroService>().CreateHeroAsync("Ada", HeroClass.CodeMage, Ct)).Success);
        return db;
    }

    private static async Task<LessonSearch> SearchAsync(TestDatabase db) =>
        new(await db.Get<ITrackService>().GetTracksAsync(Ct), db.Get<ILessonContentProvider>());

    [Theory]
    [InlineData("loops", "loops")]
    [InlineData("  LOOP ", "loops")]
    [InlineData("status codes", "methods-and-status-codes")]
    [InlineData("codes status", "methods-and-status-codes")]
    [InlineData("hello c#", "hello-csharp")]
    public async Task Words_in_a_title_put_that_lesson_first(string query, string slug)
    {
        await using var db = await NewHeroAsync();

        Assert.Equal(slug, (await SearchAsync(db)).Find(query)[0].Item.Lesson.Slug);
    }

    [Fact]
    public async Task Words_only_in_the_notes_name_the_step()
    {
        await using var db = await NewHeroAsync();

        var match = Assert.Single((await SearchAsync(db)).Find("immutable"), m => m.Item.Lesson.Slug == "dictionaries-and-sets");

        Assert.Equal("Dictionaries", match.FoundIn);
    }

    [Fact]
    public async Task Step_names_are_shown_without_code_marks()
    {
        await using var db = await NewHeroAsync();
        var search = await SearchAsync(db);

        Assert.All(search.Find("filter").Concat(search.Find("when")), m => Assert.DoesNotContain("`", m.FoundIn ?? "", StringComparison.Ordinal));
        Assert.Contains(search.Find("filter when"), m => m.FoundIn == "Catch narrowly, filter with when");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("loops xyzzy")]
    public async Task Nothing_to_find_gives_nothing(string? query)
    {
        await using var db = await NewHeroAsync();

        Assert.Empty((await SearchAsync(db)).Find(query));
    }

    [Fact]
    public async Task Danish_lessons_are_found_in_Danish_and_by_their_English_name()
    {
        using var danish = new UseLanguage("da");
        await using var db = await NewHeroAsync();
        var search = await SearchAsync(db);

        Assert.Equal("methods-and-status-codes", search.Find("statuskoder")[0].Item.Lesson.Slug);
        Assert.Contains(search.Find("status codes"), m => m.Item.Lesson.Slug == "methods-and-status-codes");
    }

    [Fact]
    public async Task A_lesson_can_be_saved_and_taken_off_again()
    {
        await using var db = await NewHeroAsync();
        var tracks = db.Get<ITrackService>();

        await tracks.SetSavedAsync("python", "loops", true, Ct);
        await tracks.SetSavedAsync("python", "loops", true, Ct); // a double click

        Assert.True(await tracks.IsSavedAsync("python", "loops", Ct));
        Assert.Equal("loops", Assert.Single((await tracks.GetTracksAsync(Ct)).SelectMany(t => t.Lessons), l => l.IsSaved).Lesson.Slug);

        await tracks.SetSavedAsync("python", "loops", false, Ct);

        Assert.False(await tracks.IsSavedAsync("python", "loops", Ct));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => tracks.SetSavedAsync("python", "no-such-lesson", true, Ct));
    }

    [Fact]
    public async Task Starting_over_clears_the_saved_lessons()
    {
        await using var db = await NewHeroAsync();
        await db.Get<ITrackService>().SetSavedAsync("python", "loops", true, Ct);

        await db.Get<IHeroService>().ResetProgressAsync(Ct);

        Assert.False(await db.Get<ITrackService>().IsSavedAsync("python", "loops", Ct));
    }
}
