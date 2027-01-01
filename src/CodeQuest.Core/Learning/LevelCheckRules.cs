namespace CodeQuest.Core.Learning;

/// <summary>The short check that suggests where to start in a region.</summary>
public static class LevelCheckRules
{
    public const int MaxQuestions = 10;
    public const int StopAfterMisses = 2;

    public static bool IsOver(IReadOnlyList<bool> answers, int questions) =>
        answers.Count >= questions || answers.Count(a => !a) >= StopAfterMisses;

    /// <summary>
    /// Which question's lesson to start on: the first one missed, or the one after the last question asked
    /// when all were right.
    /// </summary>
    /// <param name="answers">In the order the questions were asked, which is the lessons' order.</param>
    /// <param name="lessons">How many lessons are left in the region, the asked ones first.</param>
    public static int StartAt(IReadOnlyList<bool> answers, int lessons)
    {
        var missed = answers.TakeWhile(a => a).Count();
        return Math.Clamp(missed, 0, Math.Max(0, lessons - 1));
    }
}
