using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Core.Phone;

/// <summary>The learner's choices. Both reminders are off until turned on, and share one time of day.</summary>
public sealed record ReminderChoices(bool Daily, bool Cards, TimeOnly Time)
{
    public static readonly TimeOnly DefaultTime = new(19, 0);

    public static ReminderChoices Off { get; } = new(false, false, DefaultTime);
}

/// <param name="At">Local date and time.</param>
/// <param name="Route">The page a tap on the notification opens.</param>
public sealed record Reminder(string Id, DateTime At, string Title, string Body, string Route);

/// <summary>
/// iOS can't run the app when a notification fires, so the next week's notifications are written in advance,
/// as if nothing more happens. The app plans again whenever that changes. After a week away they stop.
/// </summary>
public static class ReminderPlanner
{
    public const int Days = 7;

    public static IReadOnlyList<Reminder> Plan(PhoneState state, ReminderChoices choices, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(choices);

        // Nothing to come back to yet.
        if (!state.HasHero) { return []; }

        var today = DateOnly.FromDateTime(now);
        var plan = new List<Reminder>();
        for (var i = 0; i < Days; i++)
        {
            var day = today.AddDays(i);
            var at = day.ToDateTime(choices.Time);
            if (at <= now) { continue; }

            if (choices.Daily && !(i == 0 && state.PractisedToday))
            {
                plan.Add(Daily(state, day, at));
            }

            if (choices.Cards && state.CardsDue(day) is > 0 and var due)
            {
                plan.Add(new Reminder($"cards-{day:yyyyMMdd}", at,
                    T(due == 1 ? "{0} card is due" : "{0} cards are due", due),
                    T(due == 1
                        ? "Two minutes of review and you will still know it next week."
                        : "Two minutes of review and you will still know them next week."),
                    "/review"));
            }
        }

        return plan;
    }

    private static Reminder Daily(PhoneState state, DateOnly day, DateTime at)
    {
        var alive = state.Streak > 0 && state.StreakEnds is { } ends && day <= ends;
        var next = state.NextLesson;
        var title = alive
            ? T(state.Streak == 1 ? "Your 1-day streak is waiting" : "Your {0}-day streak is waiting", state.Streak)
            : T("Time to dig");
        var body = (alive, next) switch
        {
            (true, not null) => T("One lesson keeps it going. Next up: {0}.", next.Title),
            (false, not null) => T("One lesson starts a new streak. Next up: {0}.", next.Title),
            (true, null) => T("Practise today to keep it going."),
            _ => T("Practise today to start a new streak."),
        };
        return new Reminder($"daily-{day:yyyyMMdd}", at, title, body, next?.Route ?? "/review");
    }
}
