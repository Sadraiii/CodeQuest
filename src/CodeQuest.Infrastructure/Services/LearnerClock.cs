namespace CodeQuest.Infrastructure.Services;

/// <summary>Helpers for turning "today" in the learner's local time zone into UTC ranges.</summary>
internal static class LearnerClock
{
    public static DateOnly Today(TimeProvider time) => DateOnly.FromDateTime(time.GetLocalNow().DateTime);

    /// <summary>The learner's local day of a stored UTC instant.</summary>
    public static DateOnly DateOf(DateTime utc, TimeProvider time) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), time.LocalTimeZone));

    /// <summary>The UTC instant at which the learner's current local day started.</summary>
    public static DateTime StartOfTodayUtc(TimeProvider time) => StartOfUtc(Today(time), time);

    /// <summary>The UTC instant at which a local day started.</summary>
    public static DateTime StartOfUtc(DateOnly day, TimeProvider time)
    {
        // The offset at that midnight, not now: they differ across the days the clocks change.
        var midnight = day.ToDateTime(TimeOnly.MinValue);
        return new DateTimeOffset(midnight, time.LocalTimeZone.GetUtcOffset(midnight)).UtcDateTime;
    }
}
