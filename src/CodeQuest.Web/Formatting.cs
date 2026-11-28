using System.Globalization;

namespace CodeQuest.Web;

internal static class Formatting
{
    public static string Number(int value) => value.ToString("N0", CultureInfo.InvariantCulture);

    /// <summary>"just now", "20 min ago", "3 h ago", "yesterday", "4 days ago".</summary>
    public static string Relative(DateTime utc, DateTimeOffset now)
    {
        var elapsed = now.UtcDateTime - DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        return elapsed switch
        {
            { TotalMinutes: < 1 } => "just now",
            { TotalMinutes: < 60 } => $"{(int)elapsed.TotalMinutes} min ago",
            { TotalHours: < 24 } => $"{(int)elapsed.TotalHours} h ago",
            { TotalDays: < 2 } => "yesterday",
            _ => $"{(int)elapsed.TotalDays} days ago",
        };
    }
}
