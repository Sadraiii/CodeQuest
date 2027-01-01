using CodeQuest.Mobile.Services;
using Foundation;
using UIKit;
using UserNotifications;

namespace CodeQuest.Mobile;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
    private static readonly NotificationTaps Taps = new(); // the notification center holds it weakly

    public override bool FinishedLaunching(UIApplication application, NSDictionary? launchOptions)
    {
        // Before launching ends, or a tap that started the app is lost.
        UNUserNotificationCenter.Current.Delegate = Taps;
        // A Siri shortcut (src/CodeQuest.Widgets/Shortcuts) runs in this app and says where to go.
        NSNotificationCenter.DefaultCenter.AddObserver(new NSString("CodeQuestShortcut"), notification =>
        {
            var route = notification.UserInfo?["route"] as NSString;
            MainThread.BeginInvokeOnMainThread(() => AppLinks.Open(route));
        });
        return base.FinishedLaunching(application, launchOptions!);
    }

    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
