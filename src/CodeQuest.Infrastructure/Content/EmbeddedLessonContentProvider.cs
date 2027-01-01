using System.Reflection;
using CodeQuest.Core.Learning;
using CodeQuest.Core.Localization;

namespace CodeQuest.Infrastructure.Content;

/// <summary>
/// Reads lesson notes shipped inside this assembly (<c>Content/Lessons/&lt;track&gt;/&lt;lesson&gt;.md</c>).
/// A translation sits next to it as <c>&lt;lesson&gt;.da.md</c>; lessons without one are shown in English.
/// Everything is parsed once, on first use, so a broken file fails fast and loudly.
/// </summary>
public sealed class EmbeddedLessonContentProvider : ILessonContentProvider
{
    private const string Prefix = "lessons/";

    private const string ScenePrefix = "scenes/";

    private const string SceneSuffix = ".scene";

    private const string DanishSuffix = "." + Lang.DanishCode;

    private readonly Lazy<(IReadOnlyDictionary<string, LessonContent> English, IReadOnlyDictionary<string, LessonContent> Danish)> lessons = new(Load);

    public LessonContent? Find(string trackSlug, string lessonSlug)
    {
        var key = $"{trackSlug}/{lessonSlug}";
        return (Lang.IsDanish ? Danish.GetValueOrDefault(key) : null) ?? All.GetValueOrDefault(key);
    }

    /// <summary>Every lesson with notes in English, keyed "track/lesson".</summary>
    public IReadOnlyDictionary<string, LessonContent> All => lessons.Value.English;

    /// <summary>Every lesson translated to Danish, with the same keys as <see cref="All"/>.</summary>
    public IReadOnlyDictionary<string, LessonContent> Danish => lessons.Value.Danish;

    private static (IReadOnlyDictionary<string, LessonContent>, IReadOnlyDictionary<string, LessonContent>) Load()
    {
        var assembly = typeof(EmbeddedLessonContentProvider).Assembly;
        var english = new Dictionary<string, LessonContent>(StringComparer.Ordinal);
        var danish = new Dictionary<string, LessonContent>(StringComparer.Ordinal);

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
            var content = SpreadAnswers(LessonContentParser.Parse(reader.ReadToEnd(), key), key);
            if (key.EndsWith(DanishSuffix, StringComparison.Ordinal))
            {
                danish[key[..^DanishSuffix.Length]] = content;
            }
            else
            {
                english[key] = content;
            }
        }

        AddScenes(assembly, english, danish);
        return (english, danish);
    }

    /// <summary>A scene file holds both languages. It belongs to one step of the lesson with the same name.</summary>
    private static void AddScenes(Assembly assembly, Dictionary<string, LessonContent> english, Dictionary<string, LessonContent> danish)
    {
        foreach (var name in assembly.GetManifestResourceNames())
        {
            var key = name.Replace('\\', '/');
            if (!key.StartsWith(ScenePrefix, StringComparison.Ordinal) || !key.EndsWith(SceneSuffix, StringComparison.Ordinal)) { continue; }

            key = key[ScenePrefix.Length..^SceneSuffix.Length];
            using var stream = assembly.GetManifestResourceStream(name)!;
            using var reader = new StreamReader(stream);
            var text = reader.ReadToEnd();
            foreach (var (lessons, inDanish) in new[] { (english, false), (danish, true) })
            {
                var (step, scene) = LessonSceneParser.Parse(text, key, inDanish);
                if (!lessons.TryGetValue(key, out var lesson))
                {
                    if (inDanish) { continue; }
                    throw new FormatException($"{key}.scene has no lesson.");
                }

                if (step > lesson.Steps.Count) { throw new FormatException($"{key}.scene is for step {step}, but the lesson has {lesson.Steps.Count}."); }
                lessons[key] = new LessonContent([.. lesson.Steps.Select((s, i) => i == step - 1 ? s with { Scene = scene } : s)]);
            }
        }
    }

    private static LessonContent SpreadAnswers(LessonContent lesson, string key)
    {
        // "blazor/routing.da" is a translation of "blazor/routing": keep both in the same order.
        var lessonKey = key.Split('.')[0];
        return new LessonContent([.. lesson.Steps.Select((step, i) =>
        {
            if (step.Check is not { Pieces: null } check) { return step; }
            var (options, correct) = AnswerOrder.Arrange($"{lessonKey}#{i}", check.Options, check.CorrectIndex);
            return step with { Check = check with { Options = options, CorrectIndex = correct } };
        })]);
    }
}
