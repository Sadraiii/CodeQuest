namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    /// <summary>Saving, upgrading and certificates.</summary>
    private static Dictionary<string, string> Data => new(StringComparer.Ordinal)
    {
        ["CodeQuest couldn't back up your progress, so it did not upgrade the database. Nothing was changed. Reason: {0}"] =
            "CodeQuest kunne ikke sikkerhedskopiere din fremgang og har derfor ikke opgraderet databasen. Intet er ændret. Årsag: {0}",
        ["This is a CodeQuest completion certificate. It is not an accredited qualification."] =
            "Dette er et CodeQuest-certifikat for gennemførelse. Det er ikke en akkrediteret uddannelse.",
        ["Certificate ID: {0}"] = "Certifikat-id: {0}",
        ["Certificates you have already earned are kept, with the name they were earned under."] =
            "Certifikater, du allerede har optjent, beholdes med det navn, de blev optjent under.",
        ["Your answer history, including the code you handed in, is deleted too."] =
            "Din svarhistorik slettes også, inklusive den kode, du har afleveret.",
        ["Today's rematch reward is collected"] = "Dagens omkampsbelønning er hentet",
        ["You've had today's rematch reward for this boss. It pays again tomorrow."] =
            "Du har fået dagens omkampsbelønning for denne boss. Den giver igen i morgen.",
    };
}
