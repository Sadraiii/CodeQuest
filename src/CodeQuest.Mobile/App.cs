using CodeQuest.Mobile.Services;

namespace CodeQuest.Mobile;

public sealed class App(IAppShell phone, PhoneSync sync) : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Applies the saved theme to the status bar before the page has loaded.
        phone.Theme = phone.Theme;
        var window = new Window(new MainPage()) { Title = "CodeQuest" };
        // The day, the time zone or iOS's permission may have changed while the app was away.
        window.Resumed += (_, _) =>
        {
            TimeZoneInfo.ClearCachedData();
            _ = sync.SyncAsync();
        };
        window.Stopped += (_, _) => _ = sync.SyncAsync();
        return window;
    }
}
