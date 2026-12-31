namespace CodeQuest.Core.Entities;

/// <summary>
/// A spaced-review flashcard for a cleared lesson's trial question. Cards move up a box each time
/// they're answered right and drop back to box 1 when missed (the Leitner system).
/// </summary>
public class ReviewCard : IChangeTracked
{
    public DateTime? UpdatedAtUtc { get; set; }

    public int Id { get; set; }
    public int LearnerId { get; set; }
    public int QuestionId { get; set; }
    public Question? Question { get; set; }

    /// <summary>1 (new) to <see cref="Game.ReviewRules.MaxBox"/> (mastered).</summary>
    public int Box { get; set; } = 1;

    /// <summary>The learner's local date the card is next due.</summary>
    public DateOnly DueOn { get; set; }

    public DateOnly? LastReviewedOn { get; set; }
    public int TimesReviewed { get; set; }
    public int TimesCorrect { get; set; }
}
