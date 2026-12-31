using CodeQuest.Core.Phone;
using CodeQuest.Mobile.Services;
using Foundation;
using UIKit;

namespace CodeQuest.Mobile;

// Apps built with the current iOS SDK must use the scene life cycle, or they crash at launch.
// https://devblogs.microsoft.com/dotnet/migrate-dotnet-maui-apps-uikit-scene-lifecycle/
[Register("SceneDelegate")]
public class SceneDelegate : MauiUISceneDelegate
{
    // A codequest:// link that starts the app arrives here; one that comes while it runs, below.
    public override void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        base.WillConnect(scene, session, connectionOptions);
        Open(connectionOptions.UrlContexts);
    }

    public override bool OpenUrl(UIScene scene, NSSet<UIOpenUrlContext> urlContexts)
    {
        Open(urlContexts);
        return base.OpenUrl(scene, urlContexts);
    }

    // UIKit hands over nil, not an empty set, on a normal launch.
    private static void Open(NSSet<UIOpenUrlContext>? contexts)
    {
        if (contexts is null) { return; }
        foreach (var context in contexts.ToArray<UIOpenUrlContext>())
        {
            AppLinks.Open(AppLink.Route(context.Url.AbsoluteString));
        }
    }
}
