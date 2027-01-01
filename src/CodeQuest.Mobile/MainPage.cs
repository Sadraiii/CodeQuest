using CodeQuest.Mobile.Shell;
using Microsoft.AspNetCore.Components.WebView;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebView.Maui;

namespace CodeQuest.Mobile;

/// <summary>The whole app: one web view, edge to edge. The page keeps clear of the notch itself (mobile.css).</summary>
public sealed partial class MainPage : ContentPage
{
    public MainPage()
    {
        SafeAreaEdges = SafeAreaEdges.None;
        this.SetAppThemeColor(BackgroundColorProperty, Color.FromArgb("#fffdf7"), Color.FromArgb("#1c1726"));

        var webView = new BlazorWebView { HostPage = "wwwroot/index.html" };
        webView.RootComponents.Add(new RootComponent { Selector = "#app", ComponentType = typeof(Root) });
        webView.RootComponents.Add(new RootComponent { Selector = "head::after", ComponentType = typeof(HeadOutlet) });
        // The web-language runners work in sandboxed frames written with srcdoc. The web view would treat their
        // address as a link to somewhere outside the app and stop them from loading.
        webView.UrlLoading += (_, e) =>
        {
            if (e.Url.AbsoluteUri == "about:srcdoc") { e.UrlLoadingStrategy = UrlLoadingStrategy.OpenInWebView; }
        };
        Configure(webView);
        Content = webView;
    }

    /// <summary>Platform settings, in Platforms/iOS.</summary>
    static partial void Configure(BlazorWebView webView);
}
