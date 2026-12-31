using CodeQuest.Mobile.Services;
using CodeQuest.Web.Game;
using Microsoft.Extensions.Logging;

namespace CodeQuest.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();
        builder.Logging.SetMinimumLevel(LogLevel.Warning);

        var phone = new MauiAppShell();
        // Before anything shows a text.
        AppLanguages.Apply(AppLanguages.Choose(phone.SavedLanguage, DeviceLanguage()));

        builder.Services.AddSingleton<IAppShell>(phone);
        builder.Services.AddSingleton<IFileSaver, ShareSheetFileSaver>();
#if IOS
        builder.Services.AddSingleton<IPhoneSystem, PhoneSystem>();
#endif
        builder.Services.AddSingleton(new SelfTest(Path.Combine(FileSystem.AppDataDirectory, "selftest.log")));
        builder.Services.AddCodeQuestMobile(Path.Combine(FileSystem.AppDataDirectory, "codequest.db"));
        return builder.Build();
    }

    private static string? DeviceLanguage()
    {
#if IOS
        return Foundation.NSLocale.PreferredLanguages is [var first, ..] ? first : null;
#else
        return System.Globalization.CultureInfo.CurrentUICulture.Name;
#endif
    }
}
