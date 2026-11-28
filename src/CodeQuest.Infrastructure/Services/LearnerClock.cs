namespace CodeQuest.Infrastructure.Services;

/// <summary>Helpers for turning "today" in the learner's local time zone into UTC ranges.</summary>
internal static class LearnerClock
{
    public static DateOnly Today(TimeProvider time) => DateOnly.FromDateTime(time.GetLocalNow().DateTime);

    /// <summary>The UTC instant at which the learner's current local day started.</summary>
    public static DateTime StartOfTodayUtc(TimeProvider time)
    {
        var local = time.GetLocalNow();
        var midnight = new DateTimeOffset(local.Date, local.Offset);
        return midnight.UtcDateTime;
    }
}
