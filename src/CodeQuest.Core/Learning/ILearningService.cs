using CodeQuest.Core.Game;

namespace CodeQuest.Core.Learning;

/// <summary>Everything the lesson player needs: the notes, the trial, and where the learner left off.</summary>
/// <param name="Steps">The lesson's notes. Empty when notes haven't been written yet: the player goes straight to the trial.</param>
/// <param name="ResumeStep">The step to open on. Equal to <c>Steps.Count</c> means the trial.</param>
public sealed record LessonPlayerView(LessonTrialView Trial, IReadOnlyList<LessonStep> Steps, int ResumeStep)
{
    public int TrialStep => Steps.Count;
}

public sealed record ReviewCardView(
    int CardId, QuestionView Question, string LessonTitle, string TrackName, string TrackSlug, string AccentColor, int Box);

/// <param name="Due">Cards due today, oldest due date first.</param>
/// <param name="BoxCounts">How many cards sit in each box, index 0 = box 1.</param>
public sealed record ReviewSessionView(IReadOnlyList<ReviewCardView> Due, int TotalCards, IReadOnlyList<int> BoxCounts, DateOnly? NextDueOn);

/// <param name="Scheduled">True when this answer set the card's next review (the first answer to a due card today).</param>
public sealed record ReviewAnswerResult(
    bool Correct, int Misses, string? Hint, int? CorrectIndex, string? Explanation,
    bool Scheduled, int Box, DateOnly DueOn, GameOutcome Outcome);

/// <summary>Studying: the lesson player and spaced review.</summary>
public interface ILearningService
{
    Task<LessonPlayerView?> GetLessonAsync(string trackSlug, string lessonSlug, CancellationToken cancellationToken = default);

    /// <summary>Remembers the step the learner reached, so the lesson reopens there.</summary>
    Task SaveStepAsync(int lessonId, int stepIndex, CancellationToken cancellationToken = default);

    Task<ReviewSessionView> GetReviewAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Answers a review card. Only the first answer to a due card counts: it moves the card between
    /// boxes and, if right, earns a little XP. Later answers just give feedback, with a hint first and
    /// the answer after <see cref="RewardRules.MissesBeforeReveal"/> misses.
    /// </summary>
    Task<ReviewAnswerResult> AnswerReviewAsync(int cardId, int choice, int previousMisses, CancellationToken cancellationToken = default);
}
