using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;

namespace CodeQuest.Core.Coding;

/// <summary>One stdin input and the output it must produce.</summary>
/// <param name="Hidden">Hidden tests aren't shown up front, so a solution can't just print the expected answers.</param>
public sealed record ChallengeTest(string Input, string ExpectedOutput, bool Hidden = false);

/// <summary>A file of a task besides the learner's main one.</summary>
/// <param name="Content">What the file holds, or starts with when the learner may edit it.</param>
/// <param name="Hidden">Never shown to the learner, such as the code that runs their query.</param>
public sealed record CodeFile(string Name, string Content, bool Hidden = false)
{
    /// <summary>Set on a file the learner edits. A file without one is only read.</summary>
    public string? Solution { get; init; }

    public bool Editable => !Hidden && Solution is not null;
}

/// <summary>A small program to write, checked by running it against tests.</summary>
public sealed record Challenge(
    string Slug, string Title, CodeLanguage Language, string TrackSlug, Difficulty Difficulty, int XpReward,
    string Description, string StarterCode, string Solution, IReadOnlyList<string> Hints, IReadOnlyList<ChallengeTest> Tests)
{
    /// <summary>Set on early tasks that can be built from ready-made pieces instead of typed.</summary>
    public CodePieces? Pieces { get; init; }

    private readonly string? fileName;

    /// <summary>The file that <see cref="StarterCode"/> and <see cref="Solution"/> are in.</summary>
    public string FileName { get => fileName ?? SourceFiles.EntryName(Language); init => fileName = value; }

    /// <summary>The other files, if the program is more than one.</summary>
    public IReadOnlyList<CodeFile> Files { get; init; } = [];

    /// <summary>
    /// The files to run: the learner's text for each file they may edit (its starter where none is given),
    /// and everything else as the task has it. Other names in <paramref name="edited"/> are ignored.
    /// </summary>
    public IReadOnlyList<SourceFile> Program(IReadOnlyDictionary<string, string> edited)
    {
        ArgumentNullException.ThrowIfNull(edited);
        return [
            new(FileName, edited.GetValueOrDefault(FileName, StarterCode)),
            .. Files.Select(f => new SourceFile(f.Name, f.Editable ? edited.GetValueOrDefault(f.Name, f.Content) : f.Content)),
        ];
    }

    /// <summary>The finished text of every file the learner edits.</summary>
    public IReadOnlyDictionary<string, string> Solutions =>
        Files.Where(f => f.Editable).ToDictionary(f => f.Name, f => f.Solution!).Append(new(FileName, Solution)).ToDictionary();
}

public sealed record ChallengeSummaryView(
    string Slug, string Title, CodeLanguage Language, string TrackSlug, string TrackName, string AccentColor,
    Difficulty Difficulty, int XpReward, bool IsCompleted, int Order)
{
    /// <summary>Slug prefix for bug hunts: the starter is a complete program with a bug to find.</summary>
    public const string BugHuntPrefix = "fix-";

    public bool IsBugHunt => Slug.StartsWith(BugHuntPrefix, StringComparison.Ordinal);
}

/// <param name="DescriptionHtml">Rendered from Markdown with raw HTML disabled.</param>
/// <param name="Solution">Only filled in once the learner has chosen to reveal it.</param>
public sealed record ChallengeView(
    ChallengeSummaryView Summary, string DescriptionHtml, string StarterCode,
    IReadOnlyList<ChallengeTest> VisibleTests, int HiddenTestCount,
    IReadOnlyList<string> RevealedHints, int HintCount,
    int FailedSubmissions, bool CanRevealSolution, string? Solution, bool HomeTrack, CodePieces? Pieces = null)
{
    /// <summary>The name of the file <see cref="StarterCode"/> is in.</summary>
    public string FileName { get; init; } = "";

    /// <summary>The other files the learner can see. Their solutions are filled in with <see cref="Solution"/>.</summary>
    public IReadOnlyList<CodeFile> Files { get; init; } = [];
}

public sealed record TestResultView(int Number, bool Hidden, string? Input, string? Expected, string Actual, bool Passed, RunStatus Status, string Stderr);

public sealed record SubmissionResult(
    bool Passed, RunStatus Status, string? Message, IReadOnlyList<CodeDiagnostic> Compilation, IReadOnlyList<TestResultView> Tests,
    bool FirstClear, int FailedSubmissions, bool CanRevealSolution, GameOutcome Outcome);

public interface IChallengeService
{
    Task<IReadOnlyList<ChallengeSummaryView>> GetChallengesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectView>> GetProjectsAsync(CancellationToken cancellationToken = default);
    Task<ChallengeView?> GetChallengeAsync(string slug, CancellationToken cancellationToken = default);
    Task<string?> RevealHintAsync(string slug, CancellationToken cancellationToken = default);
    /// <summary>
    /// Reveals the solution once the learner has failed enough times. With <paramref name="spendGem"/>,
    /// pays <see cref="GemRules.SolutionPeekCost"/> gems to see it sooner. Either way the task then pays no XP.
    /// </summary>
    Task<GameResult> RevealSolutionAsync(string slug, bool spendGem = false, CancellationToken cancellationToken = default);
    Task<SubmissionResult> SubmitAsync(string slug, string code, CancellationToken cancellationToken = default);
    /// <summary>Submits a task of several files: the learner's text by file name.</summary>
    Task<SubmissionResult> SubmitAsync(string slug, IReadOnlyDictionary<string, string> files, CancellationToken cancellationToken = default);
    /// <summary>Runs the task's program once, without counting it as a try.</summary>
    Task<RunOutcome> TryAsync(string slug, IReadOnlyDictionary<string, string> files, string input, CancellationToken cancellationToken = default);
}

public static class ChallengeRules
{
    /// <summary>Failed submissions before the solution can be revealed: hints first, answers later.</summary>
    public const int FailuresBeforeSolution = 2;

    /// <summary>Compares output the way a person would: ignores trailing spaces, line-ending style and trailing blank lines.</summary>
    public static bool OutputMatches(string expected, string actual) => Normalize(expected) == Normalize(actual);

    public static string Normalize(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var lines = text.ReplaceLineEndings("\n").Split('\n').Select(l => l.TrimEnd());
        return string.Join('\n', lines).TrimEnd('\n');
    }
}
