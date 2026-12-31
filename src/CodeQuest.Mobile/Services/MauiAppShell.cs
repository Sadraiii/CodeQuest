using CodeQuest.Core.Phone;

namespace CodeQuest.Mobile.Services;

/// <summary><see cref="IAppShell"/> on the phone: settings in Preferences (NSUserDefaults).</summary>
public sealed partial class MauiAppShell : IAppShell
{
    public string? SavedLanguage
    {
        get => Preferences.Default.Get<string?>("language", null);
        set => Preferences.Default.Set("language", value);
    }

    public string Theme
    {
        get => Preferences.Default.Get("theme", "auto");
        set
        {
            Preferences.Default.Set("theme", value);
            if (Application.Current is { } app)
            {
                app.UserAppTheme = value switch { "light" => AppTheme.Light, "dark" => AppTheme.Dark, _ => AppTheme.Unspecified };
            }
        }
    }

    public ReminderChoices Reminders
    {
        get => new(
            Preferences.Default.Get("remind-daily", false),
            Preferences.Default.Get("remind-cards", false),
            new TimeOnly(Preferences.Default.Get("remind-at", ReminderChoices.DefaultTime.Ticks)));
        set
        {
            Preferences.Default.Set("remind-daily", value.Daily);
            Preferences.Default.Set("remind-cards", value.Cards);
            Preferences.Default.Set("remind-at", value.Time.Ticks);
        }
    }

    public void PrintPage() => Print();

    partial void Print();
}
