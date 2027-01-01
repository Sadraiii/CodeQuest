using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.World;

namespace CodeQuest.Infrastructure.Content.World;

/// <summary>
/// The code tasks of the bigger world: three side quests from each region's character, and the harder task in
/// its secret room. They run and pay like a forge challenge, but are found on the map, not in the Forge.
/// </summary>
public static partial class WorldTasks
{
    // Lazy: the per-region lists live in other partial files.
    private static readonly Lazy<IReadOnlyList<Challenge>> all = new(() =>
        [.. Python(), .. CSharp(), .. Blazor(), .. RestApis(), .. Cybersecurity(), .. MachineLearning(), .. Algorithms(),
         .. Networking(), .. GitDockerCloud(), .. Architecture(), .. Sql(), .. JavaScript(), .. HtmlCss(), .. React()]);

    public static IReadOnlyList<Challenge> All => all.Value;

    public static Challenge? Find(string slug) => All.FirstOrDefault(c => c.Slug == slug);

    private static Challenge Quest(
        string slug, string title, CodeLanguage language, string track, Difficulty difficulty,
        string description, string starter, string solution, string[] hints, ChallengeTest[] tests) =>
        new(WorldMap.TaskSlug(track, slug), title, language, track, difficulty, WorldMap.QuestXp, description, starter, solution, hints, tests);

    private static Challenge Secret(
        string title, CodeLanguage language, string track,
        string description, string starter, string solution, string[] hints, ChallengeTest[] tests) =>
        new(WorldMap.TaskSlug(track, WorldMap.Secret), title, language, track, Difficulty.Advanced, WorldMap.SecretXp, description, starter, solution, hints, tests);
}
