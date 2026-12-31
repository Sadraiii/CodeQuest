namespace CodeQuest.Core.Localization;

// The search and the saved lessons on the Learn page.
public static partial class Danish
{
    private static readonly Dictionary<string, string> FindingLessons = new(StringComparer.Ordinal)
    {
        ["Find a lesson"] = "Find en lektion",
        ["Clear the search"] = "Ryd søgningen",
        ["No lesson matches “{0}”."] = "Ingen lektion passer til “{0}”.",
        ["Check the spelling, or try one word, such as “loops”."] = "Tjek stavningen, eller prøv med ét ord, for eksempel “loops”.",
        ["1 lesson"] = "1 lektion",
        ["{0} lessons found"] = "{0} lektioner fundet",
        ["In the notes: {0}"] = "I noterne: {0}",
        ["Saved lessons"] = "Gemte lektioner",
        ["Save lesson"] = "Gem lektion",
        ["Saved"] = "Gemt",
    };
}
