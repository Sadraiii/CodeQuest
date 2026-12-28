using System.Globalization;

namespace CodeQuest.Core.Localization;

/// <param name="Code">Two-letter ISO code, also used in lesson file names (<c>loops.da.md</c>).</param>
/// <param name="Name">The language's name in the language itself.</param>
public sealed record AppLanguage(string Code, string Name);

/// <summary>
/// The app's text helper. The English text is the key: <c>T("Start the trial")</c> returns the Danish
/// text when the current UI culture is Danish, and the English text itself when it isn't, or when no
/// translation exists. ASP.NET Core sets the culture for each request and circuit from the language
/// cookie, so callers never pass a language around.
/// <para>
/// Danish text lives in the <c>Danish.*.cs</c> files next to this one. Tests fail when a <c>T("...")</c>
/// in the source has no Danish entry.
/// </para>
/// </summary>
public static class Lang
{
    public const string English = "en";
    public const string DanishCode = "da";

    /// <summary>Languages the learner can choose, the default first.</summary>
    public static IReadOnlyList<AppLanguage> Supported { get; } = [new(English, "English"), new(DanishCode, "Dansk")];

    /// <summary>The two-letter code of the language being shown.</summary>
    public static string Current => IsDanish ? DanishCode : English;

    public static bool IsDanish => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == DanishCode;

    /// <summary>Translates a fixed text.</summary>
    public static string T(string english)
    {
        ArgumentNullException.ThrowIfNull(english);
        return IsDanish ? Danish.Find(english) ?? english : english;
    }

    /// <summary>Translates an answer option, leaving code and program output alone.</summary>
    public static string TAnswer(string english)
    {
        ArgumentNullException.ThrowIfNull(english);
        return IsDanish ? Danish.FindAnswer(english) ?? english : english;
    }

    /// <summary>Translates a text with <c>{0}</c> placeholders, then fills them in: <c>T("Lesson {0}", 3)</c>.</summary>
    public static string T(string english, params object?[] values) =>
        string.Format(CultureInfo.CurrentCulture, T(english), values);

    /// <summary>The display name of an enum value such as a difficulty, rarity or league tier.</summary>
    public static string T(Enum value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return T(value.ToString());
    }

    /// <summary>"4 Dec" or "4. dec."</summary>
    public static string ShortDate(DateOnly date) => date.ToString(IsDanish ? "d. MMM" : "d MMM", CultureInfo.CurrentCulture);

    /// <summary>"4 December 2026" or "4. december 2026".</summary>
    public static string LongDate(DateOnly date) => date.ToString(IsDanish ? "d. MMMM yyyy" : "d MMMM yyyy", CultureInfo.CurrentCulture);
}
