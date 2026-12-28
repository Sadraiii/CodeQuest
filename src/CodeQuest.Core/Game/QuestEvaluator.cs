using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

/// <summary>What the learner has done, as needed to measure quest progress.</summary>
public sealed record QuestContext(
    int LessonsToday,
    int XpToday,
    int StreakDays,
    IReadOnlyDictionary<int, int> LessonsByTrack,
    IReadOnlyDictionary<int, int> BossesByTrack,
    int CardsReviewedToday = 0,
    int ChallengesCompleted = 0,
    int LongestStreakDays = 0)
{
    public int TotalLessons => LessonsByTrack.Values.Sum();
    public int TotalBosses => BossesByTrack.Values.Sum();
}

public static class QuestEvaluator
{
    public static int Progress(Quest quest, QuestContext context)
    {
        ArgumentNullException.ThrowIfNull(quest);
        ArgumentNullException.ThrowIfNull(context);

        var raw = (quest.Kind, quest.Metric) switch
        {
            (QuestKind.Daily, QuestMetric.LessonsCompleted) => context.LessonsToday,
            (QuestKind.Daily, QuestMetric.XpEarned) => context.XpToday,
            (QuestKind.Daily, QuestMetric.CardsReviewed) => context.CardsReviewedToday,
            // A streak long enough stays done, even if it lapses before the reward is claimed.
            (_, QuestMetric.DaysActive) => context.LongestStreakDays >= quest.Target ? quest.Target : context.StreakDays,
            (_, QuestMetric.LessonsCompleted) => quest.TrackId is { } t ? context.LessonsByTrack.GetValueOrDefault(t) : context.TotalLessons,
            (_, QuestMetric.ChallengesCompleted) => context.ChallengesCompleted,
            (_, QuestMetric.BossesDefeated) => quest.TrackId is { } t ? context.BossesByTrack.GetValueOrDefault(t) : context.TotalBosses,
            _ => 0,
        };

        return Math.Clamp(raw, 0, quest.Target);
    }
}
