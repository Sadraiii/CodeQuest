namespace CodeQuest.Core.Learning;

/// <summary>Which questions extra practice asks, and which count as missed.</summary>
public static class PracticeRules
{
    public const int RoundLength = 10;

    /// <summary>
    /// A question stays missed until it is answered right on the first try. The right answer that follows a wrong
    /// one doesn't count, because by then the hint has been read.
    /// </summary>
    /// <param name="answers">Every answer to the question, oldest first; true for a right one.</param>
    public static bool IsMissed(IEnumerable<bool> answers)
    {
        var missed = false;
        var previous = true;
        foreach (var correct in answers)
        {
            if (!correct) { missed = true; }
            else if (previous) { missed = false; }
            previous = correct;
        }

        return missed;
    }

    /// <summary>A round of questions, the ones answered longest ago first, in a random order within a day.</summary>
    /// <param name="track">Only this track's questions, or every track's when null.</param>
    public static IReadOnlyList<PracticeItem> Pick(IEnumerable<PracticeItem> items, string? track, Random random) =>
        [.. items
            .Where(i => track is null || i.TrackSlug == track)
            .OrderBy(i => i.LastAnsweredUtc?.Date ?? DateTime.MinValue)
            .ThenBy(_ => random.Next())
            .Take(RoundLength)];
}
