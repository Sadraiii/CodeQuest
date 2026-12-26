using CodeQuest.Web.Components.Shared;

namespace CodeQuest.Tests.Web;

public class LessonPassagesTests
{
    [Fact]
    public void Each_code_block_goes_with_the_words_before_it()
    {
        var passages = LessonPassages.Split("<p>One</p>\n<pre>a</pre>\n<p>Two</p>\n<pre>b</pre>\n<pre>c</pre>\n<p>End</p>");

        Assert.Equal(
            [new("<p>One</p>", "<pre>a</pre>"), new("<p>Two</p>", "<pre>b</pre><pre>c</pre>", "<p>End</p>")],
            passages);
    }

    [Theory]
    [InlineData("<p>Only words</p>", "<p>Only words</p>", "", "")]
    [InlineData("<pre>a</pre><p>After</p>", "", "<pre>a</pre>", "<p>After</p>")]
    public void Notes_without_code_or_opening_with_code_are_one_passage(string html, string before, string code, string after) =>
        Assert.Equal([new(before, code, after)], LessonPassages.Split(html));
}
