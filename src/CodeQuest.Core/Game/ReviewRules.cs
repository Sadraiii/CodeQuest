using CodeQuest.Core.Localization;

namespace CodeQuest.Core.Game;

/// <summary>
/// Spaced review with Leitner boxes. Each correct answer moves a card up a box and pushes the next
/// review further out; a miss sends it back to box 1 for tomorrow.
/// </summary>
public static class ReviewRules
{
    /// <summary>Days until the next review, indexed by box - 1.</summary>
    public static readonly IReadOnlyList<int> IntervalDays = [1, 3, 7, 14, 30];

    public static int MaxBox => IntervalDays.Count;

    /// <summary>XP for a due card answered right on the first try. Small: reviewing keeps knowledge fresh, it isn't a grind.</summary>
    public const int XpPerCorrectReview = 3;

    public static IReadOnlyList<string> BoxNames =>
        [Lang.T("New"), Lang.T("Learning"), Lang.T("Familiar"), Lang.T("Strong"), Lang.T("Mastered")];

    public static string BoxName(int box) => BoxNames[Math.Clamp(box, 1, MaxBox) - 1];

    /// <summary>A newly cleared lesson's card: box 1, due tomorrow.</summary>
    public static DateOnly FirstDue(DateOnly today) => today.AddDays(IntervalDays[0]);

    /// <summary>Reviews needed before the learner's own hit rate changes the spacing.</summary>
    public const int ReviewsBeforePacing = 10;

    /// <summary>
    /// How much to stretch or shrink the days between reviews: longer for someone who nearly always remembers,
    /// shorter for someone who often doesn't.
    /// </summary>
    /// <param name="reviewed">Cards answered when due, so far.</param>
    /// <param name="right">How many of those were right first time.</param>
    public static double Pace(int reviewed, int right) =>
        reviewed < ReviewsBeforePacing ? 1
        : (double)right / reviewed >= 0.9 ? 1.3
        : (double)right / reviewed < 0.7 ? 0.7
        : 1;

    /// <summary>Days until the next review for a card in this box. A new or missed card is always back tomorrow.</summary>
    public static int Days(int box, double pace = 1) =>
        box <= 1 ? IntervalDays[0] : (int)Math.Round(IntervalDays[box - 1] * pace, MidpointRounding.AwayFromZero);

    public static (int Box, DateOnly DueOn) Next(int box, bool correct, DateOnly today, double pace = 1)
    {
        var next = correct ? Math.Min(box + 1, MaxBox) : 1;
        return (next, today.AddDays(Days(next, pace)));
    }
}
