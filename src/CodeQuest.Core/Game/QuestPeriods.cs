using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

/// <summary>When quests that come round again started their current round.</summary>
public static class QuestPeriods
{
    public static DateOnly WeekStart(DateOnly today) => today.AddDays(-(((int)today.DayOfWeek + 6) % 7));

    public static DateOnly MonthStart(DateOnly today) => new(today.Year, today.Month, 1);

    /// <summary>The first day of the round today falls in; null for quests done once and for all.</summary>
    public static DateOnly? Start(QuestKind kind, DateOnly today) => kind switch
    {
        QuestKind.Daily => today,
        QuestKind.Weekly => WeekStart(today),
        QuestKind.Monthly => MonthStart(today),
        _ => null,
    };

    public static bool IsClaimed(Quest quest, IEnumerable<QuestClaim> claims, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(quest);
        var start = Start(quest.Kind, today);
        return claims.Any(c => c.QuestId == quest.Id && (start is null || c.ClaimedOn >= start));
    }
}
