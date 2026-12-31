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
        ["Editor height"] = "Editorens højde",
        ["Editor width"] = "Editorens bredde",
        ["Drag, or use the arrow keys. Double-click for the normal size."] = "Træk, eller brug piletasterne. Dobbeltklik for normal størrelse.",
    };
}
