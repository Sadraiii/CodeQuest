using System.Globalization;
using System.Text.Json;

namespace CodeQuest.Core.Phone;

/// <summary>The JSON the Home and Lock Screen widgets read. CodeQuest.Widgets depends on these names.</summary>
public static class WidgetSnapshot
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static string ToJson(PhoneState state, DateOnly day, string language)
    {
        ArgumentNullException.ThrowIfNull(state);
        return JsonSerializer.Serialize(
            new
            {
                Version = 1,
                Language = language,
                Day = Iso(day),
                state.HasHero,
                state.Streak,
                StreakEnds = state.StreakEnds is { } ends ? Iso(ends) : null,
                state.PractisedToday,
                CardsDue = state.CardsDue(day),
                state.NextLesson,
                state.Quests,
            },
            Options);
    }

    private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
