namespace CodeQuest.Core.Phone;

/// <summary>A review card's dates, enough to tell on which days it is due.</summary>
public sealed record CardDates(DateOnly DueOn, DateOnly? LastReviewedOn);

/// <param name="Index">The lesson's number within its track, from 1.</param>
public sealed record NextLesson(string Title, string Region, string RegionSlug, int Index, int Total, string Route);

public sealed record QuestProgress(string Title, int Progress, int Target);

/// <summary>What the phone shows outside the app (reminders and widgets), with titles already translated.</summary>
/// <param name="Streak">The streak as of today, 0 if it has lapsed.</param>
/// <param name="StreakEnds">The last local day on which practising still keeps the streak, freezes included.</param>
public sealed record PhoneState(
    bool HasHero,
    int Streak,
    DateOnly? StreakEnds,
    bool PractisedToday,
    IReadOnlyList<CardDates> Cards,
    NextLesson? NextLesson,
    IReadOnlyList<QuestProgress> Quests)
{
    /// <summary>The same rule as the Review page: due by then, and not already answered that day.</summary>
    public int CardsDue(DateOnly day) => Cards.Count(c => c.DueOn <= day && c.LastReviewedOn != day);
}

public interface IPhoneStateService
{
    Task<PhoneState> GetAsync(CancellationToken cancellationToken = default);
}
