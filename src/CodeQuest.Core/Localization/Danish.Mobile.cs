namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    /// <summary>Texts only the iPhone app shows.</summary>
    private static Dictionary<string, string> Mobile => new(StringComparer.Ordinal)
    {
        ["{0} couldn't be started. Close the app and open it again."] = "{0} kunne ikke starte. Luk appen, og åbn den igen.",
        ["CodeQuest couldn't open its database. Close the app and open it again."] = "CodeQuest kunne ikke åbne sin database. Luk appen, og åbn den igen.",
    };
}
