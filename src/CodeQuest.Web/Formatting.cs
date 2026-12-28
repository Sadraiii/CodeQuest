using System.Globalization;
using CodeQuest.Core.Localization;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Web;

internal static class Formatting
{
    /// <summary>1,234 in English and 1.234 in Danish.</summary>
    public static string Number(int value) => value.ToString("N0", CultureInfo.CurrentCulture);

    /// <summary>
    /// A number for a style or SVG attribute. Always with a decimal point: CSS doesn't understand the
    /// decimal comma that Danish formatting would write.
    /// </summary>
    public static string Css(double value) => value.ToString("0.###", CultureInfo.InvariantCulture);

    /// <summary>The local date of a UTC time, for example "4 December 2026".</summary>
    public static string LongDate(DateTime utc) =>
        Lang.LongDate(DateOnly.FromDateTime(DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime()));

    /// <summary>"just now", "20 min ago", "3 h ago", "yesterday", "4 days ago".</summary>
    public static string Relative(DateTime utc, DateTimeOffset now)
    {
        var elapsed = now.UtcDateTime - DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        return elapsed switch
        {
            { TotalMinutes: < 1 } => T("just now"),
            { TotalMinutes: < 60 } => T("{0} min ago", (int)elapsed.TotalMinutes),
            { TotalHours: < 24 } => T("{0} h ago", (int)elapsed.TotalHours),
            { TotalDays: < 2 } => T("yesterday"),
            _ => T("{0} days ago", (int)elapsed.TotalDays),
        };
    }
}
