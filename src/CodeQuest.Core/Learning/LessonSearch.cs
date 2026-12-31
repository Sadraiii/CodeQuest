using System.Net;
using System.Text.RegularExpressions;
using CodeQuest.Core.Tracks;

namespace CodeQuest.Core.Learning;

/// <param name="FoundIn">The step whose notes hold the words, when the lesson's own title and summary don't.</param>
public sealed record LessonMatch(LessonStatusView Item, string? FoundIn);

/// <summary>
/// Finds lessons by words in their title, summary, region or notes. Every word must occur somewhere in the lesson.
/// Built once from the lessons in the current language, then asked on every key press.
/// </summary>
public sealed partial class LessonSearch(IEnumerable<TrackDetail> tracks, ILessonContentProvider content)
{
    private sealed record Section(string Title, string Text);

    private sealed record Entry(LessonStatusView Item, string Title, string Summary, string Place, IReadOnlyList<Section> Sections);

    private readonly List<Entry> entries = [.. tracks.SelectMany(t => t.Lessons.Select(l => new Entry(
        l,
        l.Lesson.Title,
        // The slug keeps the English words findable in a translated lesson.
        $"{l.Lesson.Summary} {l.Lesson.Slug.Replace('-', ' ')}",
        $"{t.Progress.Name} {t.Progress.Region}",
        [.. (content.Find(t.Progress.Slug, l.Lesson.Slug)?.Steps ?? []).Select(s => new Section(s.Title, PlainText(s.Html)))])))];

    /// <returns>The best matches first. Lessons that match equally well keep the order of the curriculum.</returns>
    public IReadOnlyList<LessonMatch> Find(string? query)
    {
        var words = (query ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0) { return []; }

        return [.. entries
            .Select(e => (Entry: e, Score: Score(e, words)))
            .Where(e => e.Score > 0)
            .OrderByDescending(e => e.Score)
            .Select(e => new LessonMatch(e.Entry.Item, FoundIn(e.Entry, words)))];
    }

    private static int Score(Entry entry, string[] words)
    {
        var total = 0;
        foreach (var word in words)
        {
            var score = StartsAWord(entry.Title, word) ? 16
                : entry.Title.Contains(word, StringComparison.OrdinalIgnoreCase) ? 12
                : StartsAWord(entry.Summary, word) ? 8
                : entry.Sections.Any(s => StartsAWord(s.Title, word)) ? 6
                : StartsAWord(entry.Place, word) ? 4
                : entry.Sections.Any(s => StartsAWord(s.Text, word)) ? 1
                : 0;
            if (score == 0) { return 0; }
            total += score;
        }

        return total;
    }

    private static string? FoundIn(Entry entry, string[] words)
    {
        var inNotes = words.Where(w => !entry.Title.Contains(w, StringComparison.OrdinalIgnoreCase)
            && !StartsAWord(entry.Summary, w) && !StartsAWord(entry.Place, w)).ToList();
        return inNotes.Count == 0 ? null
            : entry.Sections.MaxBy(s => inNotes.Sum(w => StartsAWord(s.Title, w) ? 3 : StartsAWord(s.Text, w) ? 1 : 0))?.Title.Replace("`", "");
    }

    /// <summary>"list" is in "a list" but not in "enlisted".</summary>
    private static bool StartsAWord(string text, string word)
    {
        for (var i = text.IndexOf(word, StringComparison.OrdinalIgnoreCase); i >= 0; i = text.IndexOf(word, i + 1, StringComparison.OrdinalIgnoreCase))
        {
            if (i == 0 || !char.IsLetterOrDigit(text[i - 1]) || !char.IsLetterOrDigit(word[0])) { return true; }
        }

        return false;
    }

    private static string PlainText(string html) => WebUtility.HtmlDecode(TagRegex().Replace(html, " "));

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex TagRegex();
}
