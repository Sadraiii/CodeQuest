using CodeQuest.Core.Entities;

namespace CodeQuest.Core.Game;

/// <summary>
/// One of the four seasonal goals. It runs for three months from the first of <paramref name="FirstMonth"/>,
/// comes back every year, and gives Lint a look.
/// </summary>
public sealed record Season(string Id, string Name, string Months, int FirstMonth, EquipmentSlot Slot, string Look)
{
    /// <summary>The first day of the round of this season that <paramref name="day"/> falls in, or null if it's out of season.</summary>
    public DateOnly? Start(DateOnly day)
    {
        var since = (day.Month - FirstMonth + 12) % 12;
        return since < Seasons.Length ? new DateOnly(day.Year, day.Month, 1).AddMonths(-since) : null;
    }
}

/// <summary>Where this season's goal stands. <paramref name="Earned"/> also counts the same season of an earlier year.</summary>
public sealed record SeasonView(Season Season, int Progress, int Target, bool Earned);

public static class Seasons
{
    /// <summary>Months in a season.</summary>
    public const int Length = 3;

    /// <summary>New lessons, new code tasks, first boss wins and due reviews it takes. Repeating things never counts.</summary>
    public const int Target = 20;

    public static IReadOnlyList<Season> All { get; } =
    [
        new("spring", "Spring goal", "March to May", 3, EquipmentSlot.LintHead, Wardrobe.Flower),
        new("summer", "Summer goal", "June to August", 6, EquipmentSlot.LintHead, Wardrobe.SunHat),
        new("autumn", "Autumn goal", "September to November", 9, EquipmentSlot.LintNeck, Wardrobe.Leaves),
        new("winter", "Winter goal", "December to February", 12, EquipmentSlot.LintHead, Wardrobe.Bobble),
    ];

    public static Season For(DateOnly day) => All.First(s => s.Start(day) is not null);

    /// <summary>How many of the days, one per thing done, fall in each round of each season.</summary>
    public static IReadOnlyDictionary<(string Season, DateOnly Start), int> Count(IEnumerable<DateOnly> days) =>
        days.Select(day => For(day) is var season ? (season.Id, Start: season.Start(day)!.Value) : default)
            .CountBy(round => round)
            .ToDictionary();
}
