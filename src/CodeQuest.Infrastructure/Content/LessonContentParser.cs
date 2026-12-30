using System.Globalization;
using CodeQuest.Core.Learning;
using Markdig;

namespace CodeQuest.Infrastructure.Content;

/// <summary>
/// Turns a lesson's Markdown notes into steps. The format is plain Markdown with two conventions:
/// <list type="bullet">
/// <item>Each <c>## Heading</c> starts a new step.</item>
/// <item>A step may end with a quick check: a line starting <c>?&gt;</c> with the prompt, then options
/// starting <c>-</c> (wrong) or <c>+</c> (right, exactly one), then <c>hint:</c> and <c>why:</c> lines.
/// If the check shows code, <c>look: 2</c> names the line Lint points at after a wrong answer.</item>
/// </list>
/// See <c>Content/Lessons/README.md</c> for an example. Raw HTML in the notes is escaped, not rendered.
/// </summary>
public static class LessonContentParser
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UsePipeTables()
        .UseEmphasisExtras()
        .DisableHtml()
        .Build();

    public static LessonContent Parse(string markdown, string source)
    {
        ArgumentNullException.ThrowIfNull(markdown);

        var lines = markdown.ReplaceLineEndings("\n").Split('\n');
        var steps = new List<LessonStep>();
        string? title = null;
        var body = new List<string>();
        var inFence = false;

        foreach (var line in lines)
        {
            if (line.TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
                inFence = !inFence;
            }

            if (!inFence && line.StartsWith("## ", StringComparison.Ordinal))
            {
                Flush();
                title = line[3..].Trim();
                continue;
            }

            if (title is null)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    throw Error(source, "Notes must start with a '## ' step heading.");
                }

                continue;
            }

            body.Add(line);
        }

        Flush();
        if (steps.Count == 0)
        {
            throw Error(source, "No steps found.");
        }

        return new LessonContent(steps);

        void Flush()
        {
            if (title is null) { return; }

            var checkStart = body.FindIndex(l => l.StartsWith("?> ", StringComparison.Ordinal));
            var prose = checkStart < 0 ? body : body[..checkStart];
            var check = checkStart < 0 ? null : ParseCheck(body[checkStart..], $"{source} / {title}");
            var html = Markdown.ToHtml(string.Join('\n', prose).Trim(), Pipeline)
                // Lab files are downloads, so Blazor's enhanced navigation must leave the link alone.
                .Replace("<a href=\"/labs/", "<a download data-enhance-nav=\"false\" href=\"/labs/", StringComparison.Ordinal);
            if (string.IsNullOrWhiteSpace(html))
            {
                throw Error(source, $"Step '{title}' has no text.");
            }

            steps.Add(new LessonStep(title, html, check));
            body.Clear();
        }
    }

    private static QuickCheck ParseCheck(List<string> lines, string source)
    {
        var prompt = lines[0][3..].Trim();
        var options = new List<string>();
        var correct = new List<int>();
        string? hint = null;
        string? why = null;
        string? code = null;
        var codeLines = 0;
        int? look = null;

        // An optional fenced code block may follow the prompt, before the options.
        var rest = lines.Skip(1).SkipWhile(l => l.Trim().Length == 0).ToList();
        if (rest.Count > 0 && rest[0].TrimStart().StartsWith("```", StringComparison.Ordinal))
        {
            var close = rest.FindIndex(1, l => l.Trim() == "```");
            if (close < 0) { throw Error(source, "The quick check's code block is never closed."); }
            code = RenderBlock(string.Join('\n', rest[..(close + 1)])).Trim();
            codeLines = close - 1;
            rest = rest[(close + 1)..];
        }

        foreach (var raw in rest)
        {
            var line = raw.Trim();
            if (line.Length == 0) { continue; }

            if (line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("+ ", StringComparison.Ordinal))
            {
                if (line[0] == '+') { correct.Add(options.Count); }
                options.Add(Inline(line[2..]));
            }
            else if (line.StartsWith("hint:", StringComparison.Ordinal))
            {
                hint = Inline(line[5..]);
            }
            else if (line.StartsWith("why:", StringComparison.Ordinal))
            {
                why = Inline(line[4..]);
            }
            else if (line.StartsWith("look:", StringComparison.Ordinal))
            {
                if (!int.TryParse(line[5..], CultureInfo.InvariantCulture, out var number) || number < 1 || number > codeLines)
                {
                    throw Error(source, $"'{line}' must be the number of a line in the check's code.");
                }
                look = number;
            }
            else
            {
                throw Error(source, $"Unexpected line in quick check: '{line}'. Checks must come last in a step.");
            }
        }

        if (options.Count < 2) { throw Error(source, "A quick check needs at least two options."); }
        if (correct.Count != 1) { throw Error(source, "A quick check needs exactly one '+' (correct) option."); }
        if (hint is null || why is null) { throw Error(source, "A quick check needs 'hint:' and 'why:' lines."); }

        return new QuickCheck(Inline(prompt), options, correct[0], hint, why, code, look);
    }

    /// <summary>Renders a Markdown block (paragraphs, code, tables) to HTML, with raw HTML escaped.</summary>
    public static string RenderBlock(string markdown) => Markdown.ToHtml(markdown ?? "", Pipeline);

    /// <summary>Renders one line of Markdown without the wrapping paragraph.</summary>
    public static string RenderInline(string markdown) => Inline(markdown ?? "");

    /// <summary>Renders a single line of Markdown (for example `code` or *emphasis*) without the wrapping paragraph.</summary>
    private static string Inline(string text)
    {
        var html = Markdown.ToHtml(text.Trim(), Pipeline).Trim();
        return html.StartsWith("<p>", StringComparison.Ordinal) && html.EndsWith("</p>", StringComparison.Ordinal) ? html[3..^4] : html;
    }

    private static FormatException Error(string source, string message) => new($"Lesson notes '{source}': {message}");
}
