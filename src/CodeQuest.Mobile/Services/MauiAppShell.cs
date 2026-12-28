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

    public void PrintPage() => Print();

    partial void Print();
}
