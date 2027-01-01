namespace CodeQuest.Core.Learning;

public enum Mastery
{
    /// <summary>Too few answers to say anything.</summary>
    Unknown,
    Shaky,
    Good,
    Strong,
}

/// <param name="Score">0 to 1, or null when there is too little to go on.</param>
/// <param name="Right">Right answers among the last <paramref name="Total"/>.</param>
/// <param name="Due">Worth practising again. It never lowers the score.</param>
public sealed record MasteryResult(double? Score, Mastery Level, int Right, int Total, bool Due)
{
    public int Wrong => Total - Right;
}

/// <summary>How well a lesson is known, from the answers given about it and its code task.</summary>
public static class MasteryRules
{
    /// <summary>Only the latest answers count, so early mistakes are forgotten once the lesson is learnt.</summary>
    public const int Window = 12;

    public const int MinimumAnswers = 3;

    /// <summary>Days without an answer after which a lesson is worth a look again.</summary>
    public const int DueAfterDays = 14;

    private const double Fade = 0.9;
    private const double CodeShare = 0.25;
    private const double StrongFrom = 0.85;
    private const double GoodFrom = 0.65;

    /// <param name="answers">The answers about one lesson, oldest first; true for a right one.</param>
    /// <param name="codePassed">Whether its code task passed, or null when it has none.</param>
    /// <param name="daysSince">Days since the latest answer, or null without one.</param>
    /// <param name="cardDue">The lesson's review card is due.</param>
    public static MasteryResult For(IReadOnlyList<bool> answers, bool? codePassed, int? daysSince, bool cardDue)
    {
        var latest = answers.Skip(Math.Max(0, answers.Count - Window)).ToList();
        var right = latest.Count(a => a);
        var due = cardDue || daysSince >= DueAfterDays;
        if (latest.Count < MinimumAnswers) { return new MasteryResult(null, Mastery.Unknown, right, latest.Count, due); }

        double sum = 0, weights = 0, weight = 1;
        for (var i = latest.Count - 1; i >= 0; i--, weight *= Fade)
        {
            weights += weight;
            if (latest[i]) { sum += weight; }
        }

        var score = sum / weights;
        if (codePassed is { } passed) { score = score * (1 - CodeShare) + (passed ? CodeShare : 0); }

        return new MasteryResult(score, LevelFor(score), right, latest.Count, due);
    }

    public static Mastery LevelFor(double? score) => score switch
    {
        null => Mastery.Unknown,
        >= StrongFrom => Mastery.Strong,
        >= GoodFrom => Mastery.Good,
        _ => Mastery.Shaky,
    };
}
