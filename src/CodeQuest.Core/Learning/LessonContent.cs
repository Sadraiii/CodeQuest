using CodeQuest.Core.Coding;

namespace CodeQuest.Core.Learning;

/// <summary>
/// A quick knowledge check inside a lesson step. It earns nothing: it's there so the learner
/// tries the idea right after reading about it, with a hint before the answer.
/// </summary>
/// <param name="CodeHtml">An optional code snippet shown under the prompt, already rendered to HTML.</param>
/// <param name="LookAt">The line of that snippet (from 1) that Lint points at after a wrong answer.</param>
public sealed record QuickCheck(
    string Prompt, IReadOnlyList<string> Options, int CorrectIndex, string Hint, string Explanation, string? CodeHtml = null, int? LookAt = null)
{
    /// <summary>Set on a check answered by building a program, by filling gaps or ordering lines. It has no options.</summary>
    public CodePieces? Pieces { get; init; }
}

/// <summary>One screen of a lesson: a short explanation (rendered HTML), an optional check and an optional moving picture.</summary>
public sealed record LessonStep(string Title, string Html, QuickCheck? Check, LessonScene? Scene = null);

/// <summary>The teaching part of a lesson. The lesson's trial follows the last step.</summary>
public sealed record LessonContent(IReadOnlyList<LessonStep> Steps);

/// <summary>Supplies lesson notes. Content is curriculum, not player data, so it lives outside the database.</summary>
public interface ILessonContentProvider
{
    /// <returns>The lesson's steps, or <see langword="null"/> if notes haven't been written for it yet.</returns>
    LessonContent? Find(string trackSlug, string lessonSlug);
}
