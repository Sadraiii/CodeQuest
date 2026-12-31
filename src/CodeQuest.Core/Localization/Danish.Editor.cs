namespace CodeQuest.Core.Localization;

/// <summary>The code editor's own texts: stopping a program, asking before Reset and resizing.</summary>
public static partial class Danish
{
    private static Dictionary<string, string> Editor => new()
    {
        ["Stop"] = "Stop",
        ["Stopped by you"] = "Stoppet af dig",
        ["You stopped the program before it finished."] = "Du stoppede programmet, før det var færdigt.",
        ["Reset wipes your code and brings back the start."] = "Nulstil sletter din kode og henter startkoden igen.",
        ["Reset takes every piece out again."] = "Nulstil tager alle brikker ud igen.",
        ["Reset my code"] = "Nulstil min kode",
        ["Keep my code"] = "Behold min kode",
        ["Save"] = "Gem",
        ["Delete"] = "Slet",
        ["Saved snippets"] = "Gemte kodestumper",
        ["Snippet name"] = "Navn på kodestumpen",
        ["Name this code"] = "Giv koden et navn",
        ["Open {0}"] = "Åbn {0}",
        ["Delete {0}"] = "Slet {0}",
        ["Replace the code saved as {0}?"] = "Erstat koden, der er gemt som {0}?",
        ["Replace"] = "Erstat",
        ["Saved as {0}."] = "Gemt som {0}.",
        ["Couldn't save: {0} snippets is the most, and each can hold {1:N0} characters."] = "Kunne ikke gemme: du kan højst have {0} kodestumper, og hver kan rumme {1:N0} tegn.",
        ["Opening {0} replaces your code, which isn't saved."] = "Åbner du {0}, bliver din kode, som ikke er gemt, erstattet.",
        ["Open it"] = "Åbn den",
        ["Delete {0}? This can't be undone."] = "Slet {0}? Det kan ikke fortrydes.",
        ["Editor height"] = "Editorens højde",
        ["Editor width"] = "Editorens bredde",
        ["Drag, or use the arrow keys. Double-click for the normal size."] = "Træk, eller brug piletasterne. Dobbeltklik for normal størrelse.",
    };
}
