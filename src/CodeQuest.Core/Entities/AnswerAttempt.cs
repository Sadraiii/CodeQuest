namespace CodeQuest.Core.Entities;

public enum AttemptKind
{
    QuickCheck = 1,
    Trial = 2,
    Boss = 3,
    Review = 4,
    CodeTask = 5,

    /// <summary>Extra practice: earns nothing and moves no review card.</summary>
    Practice = 6,
}

/// <summary>
/// One answer the learner gave, right or wrong. Content is named by slug, not row id, so histories
/// from different databases mean the same thing.
/// </summary>
public class AnswerAttempt
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public AttemptKind Kind { get; set; }

    /// <summary>
    /// "track/lesson/trial" for a lesson's trial question (also asked by bosses and reviews),
    /// "track/lesson/step number" for a quick check, or the code task's slug.
    /// </summary>
    public required string ContentKey { get; set; }

    public bool Correct { get; set; }

    /// <summary>The option picked, counted from 0. Null for code tasks and for answers from before it was kept.</summary>
    public int? Choice { get; set; }

    /// <summary>The submitted program, for code tasks only. It never leaves this database.</summary>
    public string? Code { get; set; }

    public DateTime AtUtc { get; set; }
}
