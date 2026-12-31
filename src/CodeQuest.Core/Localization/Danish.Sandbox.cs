namespace CodeQuest.Core.Localization;

public static partial class Danish
{
    /// <summary>Texts from running learner code on the computer.</summary>
    private static Dictionary<string, string> Sandbox => new(StringComparer.Ordinal)
    {
        ["Compiling took more than {0} seconds or too much memory, so it was stopped. Try breaking long expressions into smaller steps."] = "Kompileringen tog mere end {0} sekunder eller brugte for meget hukommelse, så den blev stoppet. Prøv at dele lange udtryk op i mindre trin.",
    };
}
