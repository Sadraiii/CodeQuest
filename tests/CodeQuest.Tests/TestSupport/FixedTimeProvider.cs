namespace CodeQuest.Tests.TestSupport;

/// <summary>A clock frozen at a given instant, in UTC, so tests don't depend on when they run.</summary>
public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;

    public override DateTimeOffset GetUtcNow() => Now;

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
