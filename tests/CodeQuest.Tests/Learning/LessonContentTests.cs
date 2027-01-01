using CodeQuest.Infrastructure.Content;
using CodeQuest.Infrastructure.Data;

namespace CodeQuest.Tests.Learning;

public class LessonContentTests
{
    [Fact]
    public void Every_notes_file_belongs_to_a_real_lesson_and_is_well_formed()
    {
        var provider = new EmbeddedLessonContentProvider();
        var lessons = CurriculumSeed.CreateTracks().SelectMany(t => t.Lessons.Select(l => $"{t.Slug}/{l.Slug}")).ToHashSet();

        Assert.NotEmpty(provider.All);
        Assert.All(provider.All, entry =>
        {
            Assert.Contains(entry.Key, lessons);
            Assert.InRange(entry.Value.Steps.Count, 2, 8);
            Assert.All(entry.Value.Steps, step =>
            {
                Assert.False(string.IsNullOrWhiteSpace(step.Title));
                Assert.NotNull(step.Check);
                Assert.Equal(step.Check.Options.Count, step.Check.Options.Distinct().Count());
            });
        });
    }

    [Fact]
    public void Every_lesson_in_the_curriculum_has_notes()
    {
        var provider = new EmbeddedLessonContentProvider();

        foreach (var track in CurriculumSeed.CreateTracks())
        {
            foreach (var lesson in track.Lessons)
            {
                Assert.True(provider.Find(track.Slug, lesson.Slug) is not null, $"{track.Slug}/{lesson.Slug} has no notes");
            }
        }
    }

    [Fact]
    public void A_quick_check_can_show_a_code_block()
    {
        const string markdown = """
            ## Step
            Text.

            ?> What does this print?
            ```python
            print(1 + 1)
            ```
            - `11`
            + `2`
            look: 1
            hint: Numbers add.
            why: `1 + 1` is 2.
            """;

        var check = LessonContentParser.Parse(markdown, "test").Steps[0].Check!;

        Assert.Equal(2, check.Options.Count);
        Assert.Equal(1, check.CorrectIndex);
        Assert.Equal(1, check.LookAt);
        Assert.Contains("print(1 + 1)", check.CodeHtml, StringComparison.Ordinal);
        Assert.Contains("<pre>", check.CodeHtml, StringComparison.Ordinal);
    }

    [Fact]
    public void Parser_splits_steps_renders_markdown_and_reads_checks()
    {
        const string markdown = """
            ## First
            Some **bold** text and `code`.

            ```python
            ## not a heading inside code
            print("hi")
            ```

            ?> Pick `B`
            - A
            + `B`
            hint: Not A.
            why: Because **B**.

            ## Second
            > A tip
            """;

        var content = LessonContentParser.Parse(markdown, "test");

        Assert.Equal(2, content.Steps.Count);
        var first = content.Steps[0];
        Assert.Equal("First", first.Title);
        Assert.Contains("<strong>bold</strong>", first.Html, StringComparison.Ordinal);
        Assert.Contains("## not a heading inside code", first.Html, StringComparison.Ordinal);
        Assert.Contains("language-python", first.Html, StringComparison.Ordinal);
        Assert.NotNull(first.Check);
        Assert.Equal("Pick <code>B</code>", first.Check.Prompt);
        Assert.Equal(1, first.Check.CorrectIndex);
        Assert.Equal("Because <strong>B</strong>.", first.Check.Explanation);
        Assert.Null(content.Steps[1].Check);
        Assert.Contains("<blockquote>", content.Steps[1].Html, StringComparison.Ordinal);
    }

    [Fact]
    public void Parser_escapes_raw_html()
    {
        var content = LessonContentParser.Parse("## Step\n<script>alert(1)</script>", "test");

        Assert.DoesNotContain("<script>", content.Steps[0].Html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Intro text before any step\n## Step\nText")]
    [InlineData("## Step\nText\n?> Q\n- A\n- B\nhint: h\nwhy: w")]
    [InlineData("## Step\nText\n?> Q\n+ A\n+ B\nhint: h\nwhy: w")]
    [InlineData("## Step\nText\n?> Q\n- A\n+ B\nwhy: w")]
    [InlineData("## Step\nText\n?> Q\n- A\n+ B\nlook: 1\nhint: h\nwhy: w")]
    [InlineData("## Step\nText\n?> Q\n```\na\n```\n- A\n+ B\nlook: 2\nhint: h\nwhy: w")]
    [InlineData("## Step\nText\n?> Q\n- A\n+ B\nhint: h\nwhy: w\nMore prose after the check")]
    [InlineData("## Empty step\n\n## Step\nText")]
    public void Parser_rejects_malformed_notes(string markdown)
    {
        Assert.Throws<FormatException>(() => LessonContentParser.Parse(markdown, "test"));
    }

    [Fact]
    public void Checks_can_be_built_by_filling_gaps_or_ordering_lines()
    {
        var content = LessonContentParser.Parse("""
            ## Fill
            Text.

            ?> Fill it
            ```fill
            for i in «range»(«3»):
            ```
            decoy: len
            hint: h
            why: w

            ## Order
            Text.

            ?> Order it
            ```order
            for x in items:
                print(x)
            ```
            hint: h
            why: w
            """, "test");

        var fill = content.Steps[0].Check!.Pieces!;
        Assert.Equal(["range", "3"], fill.Answers);
        Assert.Equal(["3", "len", "range"], fill.Bank);

        var order = content.Steps[1].Check!.Pieces!;
        Assert.Equal(["for x in items:", "print(x)"], order.Answers);
        // The indentation stays with the place, not with the line that goes there.
        Assert.Equal("for x in items:\n    print(x)", order.Compose(order.Answers));
    }

}
