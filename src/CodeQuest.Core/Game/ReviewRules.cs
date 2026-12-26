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

    public static (int Box, DateOnly DueOn) Next(int box, bool correct, DateOnly today)
    {
        var next = correct ? Math.Min(box + 1, MaxBox) : 1;
        return (next, today.AddDays(IntervalDays[next - 1]));
    }
}
