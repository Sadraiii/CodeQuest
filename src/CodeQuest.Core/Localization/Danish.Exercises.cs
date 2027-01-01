namespace CodeQuest.Core.Localization;

/// <summary>Code tasks of several files, and the newer kinds of exercise.</summary>
public static partial class Danish
{
    private static Dictionary<string, string> Exercises => new()
    {
        ["Files"] = "Filer",
        ["This file is only for reading."] = "Den her fil kan kun læses.",
        ["Those files can't be run."] = "De filer kan ikke køres.",
    };
}
