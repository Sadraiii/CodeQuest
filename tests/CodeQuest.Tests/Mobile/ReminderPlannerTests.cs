using System.Text.Json;
using CodeQuest.Core.Phone;
using CodeQuest.Tests.TestSupport;

namespace CodeQuest.Tests.Mobile;

public class ReminderPlannerTests
{
    private static readonly DateOnly Today = new(2026, 12, 31);
    private static readonly DateTime Noon = new(2026, 12, 31, 12, 0, 0);
    private static readonly ReminderChoices Both = new(true, true, ReminderChoices.DefaultTime);
    private static readonly NextLesson Next = new("Dictionaries & Sets", "Serpent Woods", "python", 8, 12, "/learn/python/dictionaries");

    private static PhoneState State(int streak = 7, int? endsIn = 0, bool practised = false, NextLesson? next = null, params CardDates[] cards) =>
        new(true, streak, endsIn is { } days ? Today.AddDays(days) : null, practised, cards, next ?? Next, []);

    [Fact]
    public void Plans_a_week_of_dated_daily_reminders_and_no_more()
    {
        using var english = new UseLanguage("en");

        var plan = ReminderPlanner.Plan(State(), Both, Noon);

        Assert.Equal(Enumerable.Range(0, 7).Select(i => new DateTime(2026, 12, 31, 19, 0, 0).AddDays(i)), plan.Select(r => r.At));
        Assert.Equal(7, plan.Select(r => r.Id).Distinct().Count());
        Assert.Equal("Your 7-day streak is waiting", plan[0].Title);
        Assert.Equal("One lesson keeps it going. Next up: Dictionaries & Sets.", plan[0].Body);
        Assert.Equal("/learn/python/dictionaries", plan[0].Route);
        // Without practice the streak is gone tomorrow, and the text says so.
        Assert.Equal("Time to dig", plan[1].Title);
        Assert.Equal("One lesson starts a new streak. Next up: Dictionaries & Sets.", plan[1].Body);
    }

    [Fact]
    public void Freezes_keep_the_streak_in_later_reminders()
    {
        using var english = new UseLanguage("en");

        var plan = ReminderPlanner.Plan(State(endsIn: 2), Both, Noon);

        Assert.Equal(3, plan.Count(r => r.Title == "Your 7-day streak is waiting"));
    }

    [Fact]
    public void A_practised_day_and_a_time_already_past_get_no_daily_reminder()
    {
        Assert.Equal(Today.AddDays(1), DateOnly.FromDateTime(ReminderPlanner.Plan(State(endsIn: 1, practised: true), Both, Noon)[0].At));
        Assert.Equal(Today.AddDays(1), DateOnly.FromDateTime(ReminderPlanner.Plan(State(), Both, Noon.AddHours(7))[0].At));
    }

    [Fact]
    public void Card_reminders_count_what_is_due_on_each_day()
    {
        using var english = new UseLanguage("en");
        var state = State(cards: [new(Today, Today), new(Today.AddDays(2), null)]);

        var plan = ReminderPlanner.Plan(state, Both with { Daily = false }, Noon);

        // Answered today, so not today; due again from tomorrow. The second joins it the day after.
        Assert.Equal(["1 card is due", "2 cards are due"], plan.Take(2).Select(r => r.Title));
        Assert.Equal(Today.AddDays(1), DateOnly.FromDateTime(plan[0].At));
        Assert.All(plan, r => Assert.Equal("/review", r.Route));
    }

    [Fact]
    public void Nothing_is_planned_while_both_are_off() =>
        Assert.Empty(ReminderPlanner.Plan(State(cards: new CardDates(Today, null)), ReminderChoices.Off, Noon));

    [Fact]
    public void Speaks_Danish()
    {
        using var danish = new UseLanguage("da");

        Assert.Equal("Din streak på 7 dage venter", ReminderPlanner.Plan(State(), Both, Noon)[0].Title);
    }

    [Fact]
    public void Nothing_is_planned_before_there_is_a_hero() =>
        Assert.Empty(ReminderPlanner.Plan(State(cards: new CardDates(Today, null)) with { HasHero = false }, Both, Noon));

    [Theory]
    [InlineData("en", "Your 1-day streak is waiting")]
    [InlineData("da", "Din streak på 1 dag venter")]
    public void One_day_is_singular(string language, string title)
    {
        using var culture = new UseLanguage(language);

        Assert.Equal(title, ReminderPlanner.Plan(State(streak: 1), Both, Noon)[0].Title);
    }

    [Fact]
    public void Widget_json_counts_the_cards_of_the_coming_days()
    {
        var state = State(cards: [new(Today, Today), new(Today.AddDays(2), null), new(Today.AddDays(7), null), new(Today.AddDays(8), null)]);

        using var json = JsonDocument.Parse(WidgetSnapshot.ToJson(state, Today, "en"));

        Assert.Equal(0, json.RootElement.GetProperty("cardsDue").GetInt32());
        Assert.Equal([0, 1, 2, 2, 2, 2, 2, 3], json.RootElement.GetProperty("cardsDueByDay").EnumerateArray().Select(n => n.GetInt32()));
    }

    [Fact]
    public void Widget_json_has_the_agreed_names()
    {
        var state = State(cards: new CardDates(Today, null)) with { Quests = [new("Warm-up", 1, 1)] };

        using var json = JsonDocument.Parse(WidgetSnapshot.ToJson(state, Today, "en"));
        var root = json.RootElement;

        Assert.Equal(
            ["version", "language", "day", "hasHero", "streak", "streakEnds", "practisedToday", "cardsDue", "cardsDueByDay", "nextLesson", "quests", "regions", "week"],
            root.EnumerateObject().Select(p => p.Name));
        Assert.Equal("2026-12-31", root.GetProperty("streakEnds").GetString());
        Assert.Equal(1, root.GetProperty("cardsDue").GetInt32());
        Assert.Equal(
            ["title", "region", "regionSlug", "index", "total", "route"],
            root.GetProperty("nextLesson").EnumerateObject().Select(p => p.Name));
        Assert.Equal(["title", "progress", "target"], root.GetProperty("quests")[0].EnumerateObject().Select(p => p.Name));

        using var empty = JsonDocument.Parse(WidgetSnapshot.ToJson(state with { StreakEnds = null, NextLesson = null }, Today, "da"));
        Assert.Equal(JsonValueKind.Null, empty.RootElement.GetProperty("streakEnds").ValueKind);
        Assert.Equal(JsonValueKind.Null, empty.RootElement.GetProperty("nextLesson").ValueKind);
    }

    [Theory]
    [InlineData("codequest://open?route=/review", "/review")]
    [InlineData("codequest://open?route=%2Flearn%2Fpython%2Floops", "/learn/python/loops")]
    [InlineData("codequest://open?route=//example.com", null)]
    [InlineData("codequest://open?route=/%5Cexample.com", null)]
    [InlineData("codequest://open?route=/%09/example.com", null)]
    [InlineData("codequest://open?route=https://example.com", null)]
    [InlineData("codequest://open", null)]
    [InlineData("codequest://other?route=/review", null)]
    [InlineData("https://open?route=/review", null)]
    public void Links_only_open_pages_of_the_app(string url, string? route) => Assert.Equal(route, AppLink.Route(url));
}
