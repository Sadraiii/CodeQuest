using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Content;
using CodeQuest.Infrastructure.Data;

namespace CodeQuest.Tests.Learning;

public class LessonSceneTests
{
    private const string Small = """
        step 2
        code
        x = 1
        print(x)
        end
        box x 300 x
        card one 1
        sign out 400 100 200 90 Output || Udskrift
        start
          show x out
        line 1
        en The 1 goes into `x`.
        da 1 kommer ned i `x`.
          show one 300 100
          & lint point
          drop one x
        line 2
        en It is printed.
        da Det bliver skrevet ud.
          print out 1
        """;

    private static readonly EmbeddedLessonContentProvider Provider = new();

    private static IEnumerable<(string Key, LessonStep English, LessonStep Danish)> Scenes() =>
        from lesson in Provider.All
        from pair in lesson.Value.Steps.Zip(Provider.Danish[lesson.Key].Steps)
        where pair.First.Scene is not null
        select (lesson.Key, pair.First, pair.Second);

    [Fact]
    public void Reads_the_code_the_actors_and_what_each_line_does()
    {
        var (step, scene) = LessonSceneParser.Parse(Small, "test", danish: false);

        Assert.Equal(2, step);
        Assert.True(scene.IsCode);
        Assert.Equal(["x = 1", "print(x)"], scene.Code);
        Assert.Equal(["x", "one", "out"], scene.Actors.Select(a => a.Id));
        Assert.Equal("Output", scene.Actors[2].Text);
        Assert.Equal([1, 2], scene.Beats.Select(b => b.FirstLine));
        Assert.Equal(["show", "lint", "drop"], scene.Beats[0].Moves.Select(m => m.Do));
        Assert.True(scene.Beats[0].Moves[1].With);
    }

    [Fact]
    public void One_file_holds_both_languages()
    {
        var (_, scene) = LessonSceneParser.Parse(Small, "test", danish: true);

        Assert.Equal("Udskrift", scene.Actors[2].Text);
        Assert.Equal("Det bliver skrevet ud.", scene.Beats[1].Say);
    }

    [Theory]
    [InlineData("card one 1", "cart one 1", "unknown word")]
    [InlineData("card one 1", "card x 1", "used twice")]
    [InlineData("  drop one x", "  drop two x", "nothing is called")]
    [InlineData("  drop one x", "  throw one x", "unknown move")]
    [InlineData("  drop one x", "  drop one", "can't read")]
    [InlineData("& lint point", "& lint dance", "no pose")]
    [InlineData("line 2", "line 3", "there is no line 3")]
    [InlineData("da 1 kommer ned i `x`.", "", "needs both en and da")]
    [InlineData("box x 300 x", "box x", "needs 1 numbers")]
    public void A_mistake_in_a_file_is_named(string right, string wrong, string message)
    {
        var error = Assert.Throws<FormatException>(() => LessonSceneParser.Parse(Small.Replace(right, wrong, StringComparison.Ordinal), "test", danish: false));

        Assert.StartsWith("test.scene, line ", error.Message, StringComparison.Ordinal);
        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Every_scene_file_is_shown_in_a_lesson()
    {
        var files = typeof(EmbeddedLessonContentProvider).Assembly.GetManifestResourceNames()
            .Where(name => name.EndsWith(".scene", StringComparison.Ordinal))
            .Select(name => name["scenes/".Length..^".scene".Length].Replace('\\', '/')).Order();

        Assert.Equal(files, Scenes().Select(s => s.Key).Order());
    }

    [Fact]
    public void Every_main_region_has_scenes()
    {
        string[] regions = ["python", "csharp", "blazor", "rest-apis", "cybersecurity", "machine-learning", "algorithms", "networking", "git-docker-cloud", "architecture", "sql", "html-css", "javascript", "react"];
        var counts = Scenes().CountBy(s => s.Key.Split('/')[0]).ToDictionary();

        Assert.All(regions, region => Assert.True(counts.GetValueOrDefault(region) >= 6, $"{region} has too few scenes"));
        Assert.Subset(CurriculumSeed.CreateTracks().Select(t => t.Slug).ToHashSet(), counts.Keys.ToHashSet());
    }

    [Fact]
    public void Scenes_come_before_a_question_and_are_translated()
    {
        Assert.All(Scenes(), entry =>
        {
            var (_, english, danish) = entry;
            Assert.NotNull(english.Check);
            Assert.NotNull(danish.Scene);
            Assert.Equal(english.Scene!.Beats.Count, danish.Scene.Beats.Count);
            Assert.All(english.Scene.Beats.Zip(danish.Scene.Beats), beat => Assert.NotEqual(beat.First.Say, beat.Second.Say));
            if (english.Scene.IsCode) { Assert.Equal(english.Scene.Code, danish.Scene.Code); }
        });
    }

    [Fact]
    public void Everything_stays_on_the_stage()
    {
        Assert.All(Scenes(), entry =>
        {
            var scene = entry.English.Scene!;
            var places = scene.Start.Concat(scene.Beats.SelectMany(b => b.Moves)).Where(m => m.Do is "show" or "move" && m.At.Count >= 2).Select(m => m.At);
            Assert.All(places, at => Assert.True(at[0] is >= 180 and <= 700 && at[1] is >= 50 and <= 440, $"{entry.Key}: {at[0]} {at[1]}"));
        });
    }
}
