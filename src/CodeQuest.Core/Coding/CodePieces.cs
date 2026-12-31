namespace CodeQuest.Core.Coding;

/// <summary>Part of a program line: fixed text, or a numbered gap for a piece.</summary>
public sealed record PiecePart(string Text, int? Gap = null);

/// <summary>
/// A program with gaps, and the pieces that go in them. In the template a gap is written around its
/// answer, as in <c>range(«n», «0»)</c>. Decoys are extra pieces that show a common mistake.
/// The learner's program is checked by running it, never by comparing it with the answers.
/// </summary>
public sealed class CodePieces
{
    public CodePieces(string template, params string[] decoys)
    {
        ArgumentNullException.ThrowIfNull(template);
        var answers = new List<string>();
        var lines = new List<IReadOnlyList<PiecePart>>();
        foreach (var line in template.ReplaceLineEndings("\n").Split('\n'))
        {
            var parts = new List<PiecePart>();
            var at = 0;
            while (line.IndexOf('«', at) is >= 0 and var open)
            {
                var close = line.IndexOf('»', open);
                if (close < 0) { throw new ArgumentException($"A gap is never closed: {line}", nameof(template)); }
                if (open > at) { parts.Add(new(line[at..open])); }
                parts.Add(new("", answers.Count));
                answers.Add(line[(open + 1)..close]);
                at = close + 1;
            }

            if (at < line.Length) { parts.Add(new(line[at..])); }
            lines.Add(parts);
        }

        Lines = lines;
        Answers = answers;
        // Sorted, so the order gives nothing away.
        Bank = [.. answers.Concat(decoys).Order(StringComparer.Ordinal)];
    }

    public IReadOnlyList<IReadOnlyList<PiecePart>> Lines { get; }

    /// <summary>The piece meant for each gap.</summary>
    public IReadOnlyList<string> Answers { get; }

    /// <summary>Every piece on offer, decoys included.</summary>
    public IReadOnlyList<string> Bank { get; }

    /// <summary>The program with these pieces in its gaps.</summary>
    public string Compose(IReadOnlyList<string> pieces) =>
        string.Join('\n', Lines.Select(line => string.Concat(line.Select(p => p.Gap is { } gap ? pieces[gap] : p.Text))));
}
