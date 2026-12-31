namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    /// <summary>Saving, upgrading and certificates.</summary>
    private static Dictionary<string, string> Data => new(StringComparer.Ordinal)
    {
        ["CodeQuest couldn't back up your progress, so it did not upgrade the database. Nothing was changed. Reason: {0}"] =
            "CodeQuest kunne ikke sikkerhedskopiere din fremgang og har derfor ikke opgraderet databasen. Intet er ændret. Årsag: {0}",
    };
}
