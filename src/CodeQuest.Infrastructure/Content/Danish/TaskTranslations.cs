using CodeQuest.Core.Coding;
using CodeQuest.Core.Localization;

namespace CodeQuest.Infrastructure.Content;

/// <summary>The translated words of a code task. Starter code, solution and tests are shared by all languages.</summary>
public sealed record TaskText(string Title, string Description, IReadOnlyList<string> Hints);

/// <summary>
/// Danish text for forge challenges and lesson code tasks, keyed by task slug. Expected output stays
/// in English, because submissions are compared with it exactly.
/// </summary>
public static partial class TaskTranslations
{
    // Lazy: the tables live in other partial files, whose static initialisers may run later.
    private static readonly Lazy<Dictionary<string, TaskText>> danish = new(Merge);

    private static Dictionary<string, TaskText> Merge() =>
        Forge.Concat(BugHunts).Concat(WebBugHunts).Concat(Projects).Concat(Python).Concat(CSharp).Concat(Blazor).Concat(RestApis)
            .Concat(WorldPython).Concat(WorldCSharp).Concat(WorldBlazor).Concat(WorldRestApis)
            .Concat(WorldCybersecurity).Concat(WorldMachineLearning).Concat(WorldAlgorithms)
            .Concat(WorldNetworking).Concat(WorldGitDockerCloud).Concat(WorldArchitecture).Concat(WorldSql)
            .Concat(WorldJavaScript).Concat(WorldHtmlCss).Concat(WorldReact)
            .Concat(SecurityFoundations).Concat(SecurityWeb).Concat(SecurityWeb2).Concat(SecurityPro).Concat(SecurityDeep)
            .Concat(MachineLearning1).Concat(MachineLearning2).Concat(MachineLearning3).Concat(MachineLearning4).Concat(MachineLearningDeep)
            .Concat(Algorithms1).Concat(Algorithms2).Concat(Algorithms3)
            .Concat(Architecture1).Concat(Architecture2)
            .Concat(Networking1).Concat(Networking2).Concat(Networking3)
            .Concat(Sql).Concat(JavaScript).Concat(HtmlCss).Concat(React).ToDictionary();

    public static IReadOnlyDictionary<string, TaskText> Danish => danish.Value;

    public static TaskText Localize(CodeProject project)
    {
        ArgumentNullException.ThrowIfNull(project);
        return Lang.IsDanish && ProjectNames.TryGetValue(project.Slug, out var text)
            ? new TaskText(text.Title, text.About, [])
            : new TaskText(project.Title, project.Description, []);
    }

    /// <summary>The task's text in the current language, or in English when it isn't translated.</summary>
    public static TaskText Localize(Challenge challenge)
    {
        ArgumentNullException.ThrowIfNull(challenge);
        return Lang.IsDanish && danish.Value.TryGetValue(challenge.Slug, out var text)
            ? text
            : new TaskText(challenge.Title, challenge.Description, challenge.Hints);
    }
}
