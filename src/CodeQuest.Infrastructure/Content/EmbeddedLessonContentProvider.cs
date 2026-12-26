using System.Reflection;
using CodeQuest.Core.Learning;

namespace CodeQuest.Infrastructure.Content;

/// <summary>
/// Reads lesson notes shipped inside this assembly (<c>Content/Lessons/&lt;track&gt;/&lt;lesson&gt;.md</c>).
/// Everything is parsed once, on first use, so a broken file fails fast and loudly.
/// </summary>
public sealed class EmbeddedLessonContentProvider : ILessonContentProvider
{
    private const string Prefix = "lessons/";

    private readonly Lazy<IReadOnlyDictionary<string, LessonContent>> lessons = new(Load);

    public LessonContent? Find(string trackSlug, string lessonSlug) =>
        lessons.Value.GetValueOrDefault($"{trackSlug}/{lessonSlug}");

    /// <summary>Every lesson with notes, keyed "track/lesson".</summary>
    public IReadOnlyDictionary<string, LessonContent> All => lessons.Value;

    private static Dictionary<string, LessonContent> Load()
    {
        var assembly = typeof(EmbeddedLessonContentProvider).Assembly;
        var result = new Dictionary<string, LessonContent>(StringComparer.Ordinal);

        foreach (var name in assembly.GetManifestResourceNames())
        {
            var key = name.Replace('\\', '/');
            if (!key.StartsWith(Prefix, StringComparison.Ordinal) || !key.EndsWith(".md", StringComparison.Ordinal))
            {
                continue;
            }

            key = key[Prefix.Length..^3];
            using var stream = assembly.GetManifestResourceStream(name)!;
            using var reader = new StreamReader(stream);
            result[key] = SpreadAnswers(LessonContentParser.Parse(reader.ReadToEnd(), key), key);
        }

        return result;
    }

    private static LessonContent SpreadAnswers(LessonContent lesson, string key)
    {
        // "blazor/routing.da" is a translation of "blazor/routing": keep both in the same order.
        var lessonKey = key.Split('.')[0];
        return new LessonContent([.. lesson.Steps.Select((step, i) =>
        {
            if (step.Check is not { } check) { return step; }
            var (options, correct) = AnswerOrder.Arrange($"{lessonKey}#{i}", check.Options, check.CorrectIndex);
            return step with { Check = check with { Options = options, CorrectIndex = correct } };
        })]);
    }
}
