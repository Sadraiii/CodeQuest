using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;

namespace CodeQuest.Infrastructure.Content.Exercises;

/// <summary>
/// One code task per lesson: a small program that reads stdin and prints to stdout, checked by its
/// tests in the sandbox, just like a forge challenge. Python, machine learning, cybersecurity, algorithms, architecture and networking lessons use Python; the other
/// tracks use C#. JavaScript, HTML and CSS, and React tasks run in the
/// browser (TypeScript is part of the JavaScript track). Blazor and REST API tasks model the idea in a console program, because the sandbox can't
/// host a web app. Tests check that every solution passes and every starter fails.
/// </summary>
public static partial class LessonExerciseCatalog
{
    // Lazy: the per-track lists live in other partial files, whose static initialisers may run later.
    private static readonly Lazy<IReadOnlyList<Challenge>> all = new(() => [.. Python, .. CSharp, .. Blazor, .. RestApis, .. SecurityFoundations, .. SecurityWeb, .. SecurityWeb2, .. SecurityPro, .. SecurityDeep,
        .. MachineLearning1, .. MachineLearning2, .. MachineLearning3, .. MachineLearning4, .. MachineLearningDeep,
        .. Algorithms1, .. Algorithms2, .. Algorithms3,
        .. Architecture1, .. Architecture2,
        .. Networking1, .. Networking2, .. Networking3, .. Sql1, .. Sql2,
        .. JavaScript, .. HtmlCss, .. React]);

    public static IReadOnlyList<Challenge> All => all.Value;

    /// <summary>Slugs look like <c>python.loops</c>, so they never clash with forge challenges.</summary>
    public static string SlugFor(string trackSlug, string lessonSlug) => $"{trackSlug}.{lessonSlug}";

    public static Challenge? Find(string slug) => All.FirstOrDefault(c => c.Slug == slug);

    public static Challenge? For(string trackSlug, string lessonSlug) => Find(SlugFor(trackSlug, lessonSlug));

    /// <summary>A task that is in another language than its track's says so itself, as the TypeScript ones do.</summary>
    private static CodeLanguage LanguageOf(string track) => track switch
    {
        "python" or "machine-learning" or "cybersecurity" or "algorithms" or "architecture" or "networking" or "sql" => CodeLanguage.Python,
        "javascript" => CodeLanguage.JavaScript,
        "html-css" => CodeLanguage.Html,
        "react" => CodeLanguage.React,
        _ => CodeLanguage.CSharp,
    };

    private static Challenge Task(
        string track, string lesson, string title, Difficulty difficulty, string description,
        string starter, string solution, string[] hints, ChallengeTest[] tests) =>
        new(SlugFor(track, lesson), title, LanguageOf(track), track, difficulty,
            difficulty switch { Difficulty.Beginner => 25, Difficulty.Intermediate => 35, _ => 45 },
            description, starter, solution, hints, tests);

    private static ChallengeTest Show(string input, string output) => new(input, output);

    private static ChallengeTest Hide(string input, string output) => new(input, output, Hidden: true);
}
