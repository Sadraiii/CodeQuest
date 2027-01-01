using CodeQuest.Core.Phone;
using Foundation;
using UIKit;
using UserNotifications;

namespace CodeQuest.Mobile.Services;

/// <summary><see cref="IPhoneSystem"/> with local notifications and the App Group the widgets read.</summary>
public sealed class PhoneSystem : IPhoneSystem
{
    public async Task<bool> RequestPermissionAsync()
    {
        var (granted, _) = await UNUserNotificationCenter.Current.RequestAuthorizationAsync(
            UNAuthorizationOptions.Alert | UNAuthorizationOptions.Sound);
        return granted;
    }

    public async Task<bool> IsDeniedAsync()
    {
        var settings = await UNUserNotificationCenter.Current.GetNotificationSettingsAsync();
        return settings.AuthorizationStatus == UNAuthorizationStatus.Denied;
    }

    public async Task ScheduleAsync(IReadOnlyList<Reminder> reminders)
    {
        var center = UNUserNotificationCenter.Current;
        Console.WriteLine("SYNCTRACE schedule: removing");
        center.RemoveAllPendingNotificationRequests();
        Console.WriteLine("SYNCTRACE schedule: reading settings");
        // Without permission every request fails.
        center.GetNotificationSettings(s => Console.WriteLine($"SYNCTRACE callback form answered {s.AuthorizationStatus} thread={Environment.CurrentManagedThreadId}"));
        center.GetPendingNotificationRequests(r => Console.WriteLine($"SYNCTRACE pending requests answered {r.Length}"));
        _ = Task.Run(async () =>
        {
            await Task.Delay(5000);
            center.GetNotificationSettings(s => Console.WriteLine($"SYNCTRACE from a pool thread answered {s.AuthorizationStatus}"));
        });
        var settings = await center.GetNotificationSettingsAsync();
        Console.WriteLine($"SYNCTRACE schedule: settings {settings.AuthorizationStatus}");
        if (settings.AuthorizationStatus != UNAuthorizationStatus.Authorized) { return; }

        foreach (var reminder in reminders)
        {
            using var content = new UNMutableNotificationContent
            {
                Title = reminder.Title,
                Body = reminder.Body,
                Sound = UNNotificationSound.Default,
                UserInfo = NSDictionary.FromObjectAndKey(new NSString(reminder.Route), new NSString(NotificationTaps.RouteKey)),
            };
            using var at = new NSDateComponents
            {
                // .NET's dates are Gregorian, whatever calendar the phone shows.
                Calendar = new NSCalendar(NSCalendarType.Gregorian),
                Year = reminder.At.Year,
                Month = reminder.At.Month,
                Day = reminder.At.Day,
                Hour = reminder.At.Hour,
                Minute = reminder.At.Minute,
            };
            using var trigger = UNCalendarNotificationTrigger.CreateTrigger(at, repeats: false);
            await center.AddNotificationRequestAsync(UNNotificationRequest.FromIdentifier(reminder.Id, content, trigger));
        }
    }

    public void PublishWidget(string json)
    {
        using var shared = new NSUserDefaults($"group.{NSBundle.MainBundle.BundleIdentifier}", NSUserDefaultsType.SuiteName);
        shared.SetString(json, "snapshot");
        // WidgetCenter is Swift only, so .NET reaches it through this small binding.
        new WidgetKit.WidgetCenterProxy().ReloadAllTimeLines();
    }

    public void RunShortcut(string name)
    {
        // The probe is a Swift class with no binding: send it "run:" directly.
        var probe = ObjCRuntime.Class.GetHandle("CQShortcutProbe");
        if (probe == IntPtr.Zero) { throw new InvalidOperationException("The Siri shortcuts are not in the app."); }
        using var argument = new NSString(name);
        Send(probe, ObjCRuntime.Selector.GetHandle("run:"), argument.Handle);
    }

    [System.Runtime.InteropServices.DllImport("/usr/lib/libobjc.dylib", EntryPoint = "objc_msgSend")]
    private static extern void Send(IntPtr receiver, IntPtr selector, IntPtr argument);

    public IDisposable KeepAwake() => new BackgroundTask();

    private sealed class BackgroundTask : IDisposable
    {
        private nint id;

        public BackgroundTask() => id = UIApplication.SharedApplication.BeginBackgroundTask(End);

        public void Dispose() => End();

        private void End()
        {
            if (id == UIApplication.BackgroundTaskInvalid) { return; }
            UIApplication.SharedApplication.EndBackgroundTask(id);
            id = UIApplication.BackgroundTaskInvalid;
        }
    }
}

/// <summary>A tap on a reminder opens its page.</summary>
public sealed class NotificationTaps : UNUserNotificationCenterDelegate
{
    public const string RouteKey = "route";

    public override void DidReceiveNotificationResponse(
        UNUserNotificationCenter center, UNNotificationResponse response, Action completionHandler)
    {
        var route = response.Notification.Request.Content.UserInfo[RouteKey] as NSString;
        MainThread.BeginInvokeOnMainThread(() => AppLinks.Open(route));
        completionHandler();
    }
}
