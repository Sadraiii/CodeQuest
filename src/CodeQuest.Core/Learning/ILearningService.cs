using CodeQuest.Core.Coding;
using CodeQuest.Core.Game;

namespace CodeQuest.Core.Learning;

/// <summary>Everything the lesson player needs: the notes, the trial, and where the learner left off.</summary>
/// <param name="Steps">The lesson's notes. Empty when notes haven't been written yet: the player goes straight to the trial.</param>
/// <param name="ResumeStep">The step to open on. Equal to <see cref="TrialStep"/> means the trial.</param>
/// <param name="CodeTask">The lesson's code task, shown as the step after the notes. Null when the lesson has none.</param>
public sealed record LessonPlayerView(LessonTrialView Trial, IReadOnlyList<LessonStep> Steps, int ResumeStep, ChallengeView? CodeTask = null)
{
    /// <summary>The code task's step, right after the notes. Only meaningful when <see cref="CodeTask"/> is set.</summary>
    public int CodeStep => Steps.Count;

    public int TrialStep => Steps.Count + (CodeTask is null ? 0 : 1);
}

public sealed record ReviewCardView(
    int CardId, QuestionView Question, string LessonTitle, string TrackName, string TrackSlug, string AccentColor, int Box, string LessonSlug);

/// <summary>A question to practise: a cleared lesson's trial question, or a quick check from its notes.</summary>
/// <param name="ContentKey">Names the question in the answer history, see <see cref="Entities.AnswerAttempt.ContentKey"/>.</param>
/// <param name="Step">The step of the notes (0-based) the question belongs to. Null for the trial, which is about the whole lesson.</param>
/// <param name="Missed">Answered wrong, and not right on the first try since.</param>
/// <param name="LastAnsweredUtc">Null when it isn't in the answer history.</param>
public sealed record PracticeItem(
    string ContentKey, QuickCheck Check, string LessonTitle, string TrackName, string TrackSlug, string LessonSlug,
    int? Step, bool Missed, DateTime? LastAnsweredUtc);

/// <param name="Due">Cards due today, oldest due date first.</param>
/// <param name="BoxCounts">How many cards sit in each box, index 0 = box 1.</param>
public sealed record ReviewSessionView(
    IReadOnlyList<ReviewCardView> Due, int TotalCards, IReadOnlyList<int> BoxCounts, DateOnly? NextDueOn, double Pace = 1);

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

    /// <summary>Adds a quick check answer to the history. <paramref name="stepIndex"/> counts the lesson's notes from 0.</summary>
    Task RecordQuickCheckAsync(int lessonId, int stepIndex, bool correct, int? choice = null, CancellationToken cancellationToken = default);

    Task<ReviewSessionView> GetReviewAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Answers a review card. Only the first answer to a due card counts: it moves the card between
    /// boxes and, if right, earns a little XP. Later answers just give feedback, with a hint first and
    /// the answer after <see cref="RewardRules.MissesBeforeReveal"/> misses.
    /// </summary>
    Task<ReviewAnswerResult> AnswerReviewAsync(int cardId, int choice, int previousMisses, CancellationToken cancellationToken = default);

    /// <summary>
    /// Every question from the cleared lessons that can be practised now. Questions that are due for review
    /// are left out, so practice doesn't give their answer away.
    /// </summary>
    Task<IReadOnlyList<PracticeItem>> GetPracticeAsync(CancellationToken cancellationToken = default);

    /// <summary>Adds an answer given in practice to the history. It earns nothing and moves no review card.</summary>
    Task RecordPracticeAsync(string contentKey, bool correct, int? choice = null, CancellationToken cancellationToken = default);
}
