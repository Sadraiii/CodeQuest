using Foundation;

namespace CodeQuest.Mobile;

// Apps built with the current iOS SDK must use the scene life cycle, or they crash at launch.
// https://devblogs.microsoft.com/dotnet/migrate-dotnet-maui-apps-uikit-scene-lifecycle/
[Register("SceneDelegate")]
public class SceneDelegate : MauiUISceneDelegate;
