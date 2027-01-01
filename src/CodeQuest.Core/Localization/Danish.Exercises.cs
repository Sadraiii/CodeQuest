namespace CodeQuest.Core.Localization;

/// <summary>Code tasks of several files, and the newer kinds of exercise.</summary>
public static partial class Danish
{
    private static Dictionary<string, string> Exercises => new()
    {
        ["Files"] = "Filer",
        ["This file is only for reading."] = "Den her fil kan kun læses.",
        ["Those files can't be run."] = "De filer kan ikke køres.",
        ["Check"] = "Tjek",
        ["Tap a piece to put it in the marked gap."] = "Tryk på en brik for at lægge den i det markerede hul.",
        ["Here is one way that works. Build it to continue."] = "Her er en måde, der virker. Byg den for at komme videre.",
    };
}
