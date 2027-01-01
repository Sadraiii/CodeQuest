namespace CodeQuest.Core.Localization;

/// <summary>
/// The Danish texts, keyed by the English ones. Split over partial files by subject:
/// <c>Interface</c> (pages and messages), <c>Game</c> (quests, bosses, loot, curriculum),
/// <c>Questions</c> (lesson trials), <c>Lint</c>, <c>Mobile</c> (the iPhone app), <c>FindingLessons</c>, <c>Practice</c>, <c>Insights</c>, <c>Backup</c>,
/// <c>Data</c> (saving, upgrades, certificates), <c>Quests</c> (weekly and monthly quests, newer achievements),
/// <c>Editor</c> (the code editor) <c>Web*</c> (the runner and the web regions) <c>Security*</c> (the cybersecurity track) <c>Algorithms*</c>, <c>Architecture*</c>, <c>Networking*</c> and <c>GitDockerCloud*</c> (those regions).
/// </summary>
public static partial class Danish
{
    private static readonly Lazy<Dictionary<string, string>> all = new(Merge);

    public static IReadOnlyDictionary<string, string> All => all.Value;

    /// <returns>The Danish text, or <see langword="null"/> when it hasn't been translated.</returns>
    public static string? Find(string english) => all.Value.GetValueOrDefault(english);

    /// <summary>
    /// An answer option in Danish. Looks only at the question texts: options are often code or program
    /// output, and "Hello, Python" must stay as it is even though a lesson has that title.
    /// </summary>
    public static string? FindAnswer(string english) =>
        Questions.GetValueOrDefault(english) ?? AnswerTables.Select(t => t.GetValueOrDefault(english)).FirstOrDefault(d => d is not null);

    private static IEnumerable<Dictionary<string, string>> AnswerTables =>
        [MachineLearning1, MachineLearning2, MachineLearning3, MachineLearning4, AlgorithmsQuestions, ArchitectureQuestions, SqlQuestions, NetworkingQuestions, GitDockerCloudQuestions, JavaScriptQuestions, HtmlCssQuestions, ReactQuestions, .. DeepTables,
         SecurityFoundations, SecurityWeb, SecurityWeb2, SecurityPro];

    private static IEnumerable<Dictionary<string, string>> DeepTables => [PythonDeep, CSharpDeep, BlazorDeep, RestApisDeep, CybersecurityDeep, MachineLearningDeep];

    /// <summary>
    /// Runs on first use, because the tables live in other partial files whose static initialisers may
    /// run later. Throws if two tables translate the same English text, so each text has one place.
    /// </summary>
    private static Dictionary<string, string> Merge()
    {
        var result = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (english, danish) in Interface.Concat(Game).Concat(Questions).Concat(Lint).Concat(Mobile).Concat(Sandbox).Concat(Editor).Concat(FindingLessons)
            .Concat(SecurityFoundations).Concat(SecurityWeb).Concat(SecurityWeb2).Concat(SecurityPro)
            .Concat(MachineLearning1).Concat(MachineLearning2).Concat(MachineLearning3).Concat(MachineLearning4)
            .Concat(MachineLearningGame).Concat(Data).Concat(Quests).Concat(Practice).Concat(Insights).Concat(Backup).Concat(World).Concat(Exercises)
            .Concat(AlgorithmsQuestions).Concat(AlgorithmsGame)
            .Concat(ArchitectureQuestions).Concat(ArchitectureGame)
            .Concat(NetworkingQuestions).Concat(NetworkingGame)
            .Concat(GitDockerCloudQuestions).Concat(GitDockerCloudGame).Concat(Wardrobe).Concat(SeasonGoals)
            .Concat(JavaScriptQuestions).Concat(HtmlCssQuestions).Concat(ReactQuestions).Concat(WebGame).Concat(SqlQuestions).Concat(SqlGame))
        {
            result.Add(english, danish);
        }

        // The deeper maps repeat some answer options ("int", "200 OK"), so a repeat keeps the first translation.
        foreach (var (english, danish) in DeepTables.SelectMany(t => t))
        {
            result.TryAdd(english, danish);
        }

        return result;
    }
}
