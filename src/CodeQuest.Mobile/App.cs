using CodeQuest.Mobile.Services;

namespace CodeQuest.Mobile;

public sealed class App(IAppShell phone) : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Applies the saved theme to the status bar before the page has loaded.
        phone.Theme = phone.Theme;
        return new Window(new MainPage()) { Title = "CodeQuest" };
    }
}
