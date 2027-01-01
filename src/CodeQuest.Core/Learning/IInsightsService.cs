namespace CodeQuest.Core.Learning;

/// <param name="CanPractise">The lesson is cleared, so extra practice has questions from it.</param>
/// <param name="DaysSince">Days since the latest answer about it, or null without one.</param>
public sealed record LessonInsight(
    string TrackSlug, string TrackName, string LessonSlug, string Title, MasteryResult Mastery, bool CodePassed, int? DaysSince, bool CanPractise);

/// <param name="Lessons">The lessons that are cleared or have answers.</param>
/// <param name="Score">The average of the lessons that have one.</param>
public sealed record RegionInsight(
    string Slug, string Name, int Cleared, int LessonCount, double? Score, IReadOnlyList<LessonInsight> Lessons)
{
    public int Due => Lessons.Count(l => l.Mastery.Due);
}

/// <summary>A question answered wrong. The texts are HTML.</summary>
/// <param name="Given">What was answered, or null for answers from before that was kept.</param>
/// <param name="Step">The step of the lesson's notes (0-based), or null for the trial.</param>
public sealed record Mistake(
    string TrackSlug, string TrackName, string LessonSlug, string LessonTitle, string Prompt, string? CodeHtml,
    string? Given, string Right, int? Step, DateTime AtUtc);

/// <param name="Since">The first day in the answer history, or null when nothing has been answered.</param>
/// <param name="Weak">The shaky lessons, weakest first.</param>
/// <param name="Retention">Empty until there are four weeks of answers.</param>
public sealed record LearningInsights(
    DateOnly? Since, IReadOnlyList<RegionInsight> Regions, IReadOnlyList<LessonInsight> Weak,
    IReadOnlyList<Mistake> Mistakes, IReadOnlyList<RetentionWeek> Retention);

public sealed record LevelCheckQuestion(QuickCheck Check, string LessonSlug, string LessonTitle);

/// <param name="Lessons">The lessons not yet cleared, in order. A question asks about the lesson at the same position.</param>
public sealed record LevelCheckView(
    string TrackSlug, string TrackName, IReadOnlyList<(string Slug, string Title)> Lessons, IReadOnlyList<LevelCheckQuestion> Questions);

/// <summary>What the answer history says about the learner, and the level check.</summary>
public interface IInsightsService
{
    Task<LearningInsights> GetAsync(CancellationToken cancellationToken = default);

    /// <summary>Null when the region doesn't exist or has fewer than two lessons left to skip between.</summary>
    Task<LevelCheckView?> GetLevelCheckAsync(string trackSlug, CancellationToken cancellationToken = default);

    /// <summary>Opens the region's lessons up to this one. Nothing is cleared, nothing is paid, and nothing opened before is locked.</summary>
    Task OpenUpToAsync(string trackSlug, string lessonSlug, CancellationToken cancellationToken = default);
}
