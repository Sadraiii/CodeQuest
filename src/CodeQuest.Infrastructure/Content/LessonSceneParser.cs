using System.Globalization;
using CodeQuest.Core.Learning;

namespace CodeQuest.Infrastructure.Content;

/// <summary>
/// Reads a <c>.scene</c> file: the code, the things on the stage and what each line does to them.
/// The format is described in <c>Content/Scenes/README.md</c>. A mistake in a file throws with its line number.
/// </summary>
public static class LessonSceneParser
{
    /// <summary>How many numbers each kind of thing takes.</summary>
    private static readonly Dictionary<string, (int Least, int Most)> Kinds = new(StringComparer.Ordinal)
    {
        ["box"] = (1, 2), ["card"] = (0, 0), ["tag"] = (0, 0), ["chip"] = (0, 0), ["sign"] = (4, 4), ["zone"] = (4, 4),
        ["gate"] = (1, 1), ["dot"] = (2, 2), ["thread"] = (4, 4), ["bar"] = (3, 3), ["curve"] = (4, 200),
    };

    /// <summary>What a move needs after its ids: how many numbers, and whether text follows.</summary>
    private static readonly Dictionary<string, (int[] Numbers, bool Text)> Moves = new(StringComparer.Ordinal)
    {
        ["show"] = ([0, 2], false), ["hide"] = ([0], false), ["move"] = ([2, 3], false), ["drop"] = ([0], false), ["lift"] = ([0], false),
        ["text"] = ([0], true), ["print"] = ([0], true), ["good"] = ([0], false), ["bad"] = ([0], false), ["quiet"] = ([0], false),
        ["plain"] = ([0], false), ["one"] = ([0], false), ["two"] = ([0], false), ["open"] = ([0], false), ["shut"] = ([0], false),
        ["shake"] = ([0], false), ["nod"] = ([0], false), ["grow"] = ([1], false), ["bend"] = ([4], false), ["wait"] = ([1], false),
        ["lint"] = ([0], false),
    };

    private static readonly string[] Poses = ["lint", "point", "hint", "cheer", "think", "brave", "rest"];

    public static (int Step, LessonScene Scene) Parse(string text, string source, bool danish)
    {
        ArgumentNullException.ThrowIfNull(text);

        var step = 0;
        var isCode = true;
        var code = new List<string>();
        var actors = new List<SceneActor>();
        var start = new List<SceneMove>();
        var beats = new List<SceneBeat>();
        List<SceneMove>? moves = null;
        (int First, int Last) at = default;
        string? say = null, saySame = null;
        var inCode = false;
        var number = 0;

        foreach (var raw in text.ReplaceLineEndings("\n").Split('\n'))
        {
            number++;
            if (inCode)
            {
                if (raw == "end") { inCode = false; } else { code.Add(isCode ? raw : Pick(raw)); }
                continue;
            }

            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("//", StringComparison.Ordinal)) { continue; }

            if (raw[0] == ' ')
            {
                (moves ?? throw Wrong("a move before \"start\" or \"line\"")).Add(Move(line));
                continue;
            }

            var space = line.IndexOf(' ', StringComparison.Ordinal);
            var word = space < 0 ? line : line[..space];
            var rest = space < 0 ? "" : line[(space + 1)..].Trim();
            switch (word)
            {
                case "step": step = Whole(rest); break;
                case "code": inCode = true; break;
                case "words": inCode = true; isCode = false; break;
                case "start": moves = start; break;
                case "line":
                    EndBeat();
                    var range = rest.Split('-');
                    at = (Whole(range[0]), Whole(range[^1]));
                    if (at.First < 1 || at.Last < at.First || at.Last > code.Count) { throw Wrong($"there is no line {rest}"); }
                    moves = [];
                    break;
                case "en": say = rest; break;
                case "da": saySame = rest; break;
                default: actors.Add(Actor(word, rest)); break;
            }
        }

        EndBeat();
        if (step < 1 || code.Count == 0 || beats.Count == 0) { throw Wrong("a scene needs a step, code and at least one line"); }
        return (step, new LessonScene(code, isCode, actors, start, beats));

        void EndBeat()
        {
            if (at.First == 0) { return; }
            if (string.IsNullOrEmpty(say) || string.IsNullOrEmpty(saySame)) { throw Wrong($"line {at.First} needs both en and da"); }
            beats.Add(new SceneBeat(at.First, at.Last, danish ? saySame : say, moves!));
            say = saySame = null;
        }

        SceneActor Actor(string kind, string rest)
        {
            if (!Kinds.TryGetValue(kind, out var numbers)) { throw Wrong($"unknown word \"{kind}\""); }
            var words = rest.Split(' ', 2);
            var id = words[0];
            if (id.Length == 0 || actors.Any(a => a.Id == id)) { throw Wrong($"\"{id}\" is missing or used twice"); }
            var (values, left) = Numbers(words.Length > 1 ? words[1] : "", numbers.Most);
            if (values.Count < numbers.Least) { throw Wrong($"{kind} needs {numbers.Least} numbers"); }
            return new SceneActor(kind, id, values, Pick(left));
        }

        SceneMove Move(string line)
        {
            var with = line.StartsWith("& ", StringComparison.Ordinal);
            var words = (with ? line[2..] : line).Split(' ', 2);
            var name = words[0];
            if (!Moves.TryGetValue(name, out var needs)) { throw Wrong($"unknown move \"{name}\""); }
            var rest = words.Length > 1 ? words[1].Trim() : "";
            if (name == "lint")
            {
                return Poses.Contains(rest) ? new SceneMove(name, [], [], rest, with) : throw Wrong($"Lint has no pose \"{rest}\"");
            }

            var ids = new List<string>();
            while (rest.Length > 0 && (!needs.Text || ids.Count == 0))
            {
                var next = rest.Split(' ', 2);
                if (double.TryParse(next[0], NumberStyles.Float, CultureInfo.InvariantCulture, out _)) { break; }
                if (actors.All(a => a.Id != next[0])) { throw Wrong($"nothing is called \"{next[0]}\""); }
                ids.Add(next[0]);
                rest = next.Length > 1 ? next[1].Trim() : "";
            }

            var (values, left) = needs.Text ? ([], rest) : Numbers(rest, 9);
            if (!needs.Numbers.Contains(values.Count) || (!needs.Text && left.Length > 0) || (needs.Text && left.Length == 0)
                || (name != "wait" && ids.Count == 0) || (values.Count > 0 && ids.Count > 1) || (name == "drop" && ids.Count != 2))
            {
                throw Wrong($"can't read \"{line}\"");
            }

            return new SceneMove(name, ids, values, Pick(left), with);
        }

        (List<double> Values, string Left) Numbers(string rest, int most)
        {
            var values = new List<double>();
            while (rest.Length > 0 && values.Count < most)
            {
                var next = rest.Split(' ', 2);
                if (!double.TryParse(next[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var value)) { break; }
                values.Add(value);
                rest = next.Length > 1 ? next[1].Trim() : "";
            }

            return (values, rest);
        }

        // "Browser || Browseren" is a text in both languages. "\n" starts a new line.
        string Pick(string both)
        {
            var parts = both.Split(" || ");
            return parts[danish ? ^1 : 0].Trim().Replace("\\n", "\n", StringComparison.Ordinal);
        }

        int Whole(string value) =>
            int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var whole) ? whole : throw Wrong($"\"{value}\" is not a number");

        FormatException Wrong(string what) => new($"{source}.scene, line {number}: {what}.");
    }
}
