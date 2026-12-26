namespace CodeQuest.Infrastructure.Services;

/// <summary>Helpers for turning "today" in the learner's local time zone into UTC ranges.</summary>
internal static class LearnerClock
{
    public static DateOnly Today(TimeProvider time) => DateOnly.FromDateTime(time.GetLocalNow().DateTime);

    /// <summary>The UTC instant at which the learner's current local day started.</summary>
    public static DateTime StartOfTodayUtc(TimeProvider time)
    {
        // The offset at midnight, not now: they differ on the days the clocks change.
        var midnight = time.GetLocalNow().Date;
        return new DateTimeOffset(midnight, time.LocalTimeZone.GetUtcOffset(midnight)).UtcDateTime;
    }
}
