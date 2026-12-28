using Microsoft.AspNetCore.Components.WebView.Maui;
using UIKit;
using WebKit;

namespace CodeQuest.Mobile
{
    public sealed partial class MainPage
    {
        internal static WeakReference<WKWebView>? Web { get; private set; }

        static partial void Configure(BlazorWebView webView) => webView.BlazorWebViewInitialized += (_, e) =>
        {
            var web = e.WebView;
            Web = new WeakReference<WKWebView>(web);

            // The page handles the safe areas; without this UIKit would inset it a second time.
            web.ScrollView.ContentInsetAdjustmentBehavior = UIScrollViewContentInsetAdjustmentBehavior.Never;
            web.AllowsBackForwardNavigationGestures = true; // swipe from the edge to go back
            web.AllowsLinkPreview = false;
            // No white flash before the page paints in dark mode.
            web.Opaque = false;
            web.BackgroundColor = UIColor.Clear;
        };
    }
}

namespace CodeQuest.Mobile.Services
{
    public sealed partial class MauiAppShell
    {
        partial void Print() => MainThread.BeginInvokeOnMainThread(() =>
        {
            if (MainPage.Web is null || !MainPage.Web.TryGetTarget(out var web)) { return; }

            var info = UIPrintInfo.PrintInfo;
            info.JobName = "CodeQuest";
            info.OutputType = UIPrintInfoOutputType.General;

            var printer = UIPrintInteractionController.SharedPrintController;
            printer.PrintInfo = info;
            printer.PrintFormatter = web.ViewPrintFormatter;
            printer.Present(true, (_, _, _) => { });
        });
    }
}
