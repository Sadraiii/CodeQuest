namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    /// <summary>Texts only the iPhone app shows.</summary>
    private static Dictionary<string, string> Mobile => new(StringComparer.Ordinal)
    {
        ["{0} couldn't be started. Close the app and open it again."] = "{0} kunne ikke starte. Luk appen, og åbn den igen.",
        ["CodeQuest couldn't open its database. Close the app and open it again."] = "CodeQuest kunne ikke åbne sin database. Luk appen, og åbn den igen.",
        ["Reminders"] = "Påmindelser",
        ["Daily reminder"] = "Daglig påmindelse",
        ["Cards due"] = "Kort til gentagelse",
        ["Off"] = "Fra",
        ["On"] = "Til",
        ["Remind me at"] = "Mind mig om det kl.",
        ["Both reminders use this time. The daily one skips days you've already practised. They stop after a week away."] = "Begge påmindelser bruger dette tidspunkt. Den daglige springer dage over, hvor du allerede har øvet. De stopper efter en uge væk.",
        ["Notifications are turned off for CodeQuest. Open iPhone Settings, choose Notifications, then CodeQuest, and allow them."] = "Notifikationer er slået fra for CodeQuest. Åbn Indstillinger på din iPhone, vælg Notifikationer, derefter CodeQuest, og tillad dem.",
        ["Your {0}-day streak is waiting"] = "Din streak på {0} dage venter",
        ["Your 1-day streak is waiting"] = "Din streak på 1 dag venter",
        ["Time to dig"] = "Tid til at grave",
        ["One lesson keeps it going. Next up: {0}."] = "Én lektion holder den i gang. Næste: {0}.",
        ["One lesson starts a new streak. Next up: {0}."] = "Én lektion starter en ny streak. Næste: {0}.",
        ["Practise today to keep it going."] = "Øv dig i dag for at holde den i gang.",
        ["Practise today to start a new streak."] = "Øv dig i dag for at starte en ny streak.",
        ["{0} card is due"] = "{0} kort er klar til gentagelse",
        ["{0} cards are due"] = "{0} kort er klar til gentagelse",
        ["Two minutes of review and you will still know it next week."] = "To minutters repetition, og du kan det stadig i næste uge.",
        ["Two minutes of review and you will still know them next week."] = "To minutters repetition, og du kan dem stadig i næste uge.",
    };
}
