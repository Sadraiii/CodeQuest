using System.Text.RegularExpressions;
using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Localization;
using CodeQuest.Core.Progression;
using CodeQuest.Infrastructure.Content;
using CodeQuest.Infrastructure.Content.Challenges;
using CodeQuest.Infrastructure.Content.Exercises;
using CodeQuest.Infrastructure.Content.World;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.CodeAnalysis.CSharp;

namespace CodeQuest.Tests.Localization;

/// <summary>Keeps the Danish texts complete: new English text without a translation fails here by name.</summary>
public partial class DanishTextTests
{
    /// <summary>Text that reads the same in both languages, or is a name or code.</summary>
    private static readonly HashSet<string> SameInBoth = ["Python", "C#", "Blazor", "Generics", "Dependency Injection", "LINQ"];

    [Fact]
    public void Every_text_passed_to_T_has_a_Danish_entry()
    {
        var files = Directory.EnumerateFiles(SourceRoot(), "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".razor", StringComparison.Ordinal) || f.EndsWith(".cs", StringComparison.Ordinal))
            .Where(f => !f.Split(Path.DirectorySeparatorChar).Any(part => part is "obj" or "bin" or "Localization"));

        var missing = files
            .SelectMany(f => TextsIn(File.ReadAllText(f)).Select(text => (File: Path.GetFileName(f), Text: text)))
            .Where(t => Danish.Find(t.Text) is null)
            .Select(t => $"{t.File}: {t.Text}")
            .Distinct()
            .ToList();

        Assert.True(missing.Count == 0, "Add these to Danish.*.cs:\n" + string.Join('\n', missing));
    }

    /// <summary>These components keep their labels in a list and call <c>T(label)</c>, which the test above can't see.</summary>
    [Theory]
    [InlineData("Layout/NavMenu.razor")]
    [InlineData("Layout/SectionTabs.razor")]
    [InlineData("Shared/ThemePicker.razor")]
    public void Every_label_kept_in_a_list_has_a_Danish_entry(string component)
    {
        var source = File.ReadAllText(Path.Combine(SourceRoot(), "CodeQuest.Web", "Components", component));
        var labels = LabelRegex().Matches(source[source.IndexOf("@code", StringComparison.Ordinal)..]).Select(m => m.Groups[1].Value).ToList();

        Assert.NotEmpty(labels);
        Assert.All(labels, label => Assert.True(Danish.Find(label) is not null, $"Add to Danish.*.cs: {label}"));
    }

    [Fact]
    public void All_game_and_curriculum_content_is_translated()
    {
        var tracks = CurriculumSeed.CreateTracks();
        IEnumerable<string?> texts =
        [
            .. tracks.SelectMany(t => new[] { t.Name, t.Region, t.RegionLore, t.Tagline, t.Description }),
            .. tracks.SelectMany(t => t.Lessons).SelectMany(l => new[] { l.Title, l.Summary }),
            .. GameContentSeed.CreateQuests().SelectMany(q => new[] { q.Title, q.Description, q.Story }),
            .. GameContentSeed.CreateItems().SelectMany(i => new[] { i.Name, i.Description }),
            .. GameContentSeed.CreateBosses().SelectMany(b => new[] { b.Boss.Name, b.Boss.Epithet, b.Boss.Lore }),
            .. GameContentSeed.CreateAchievements().SelectMany(a => new[] { a.Name, a.Description }),
            .. QuestionBank.Create().Values.SelectMany(q => new[] { q.Prompt, q.Hint, q.Explanation }),
            .. HeroClasses.All.SelectMany(c => new[] { c.Name, c.Tagline, c.Attribute }),
            .. Enumerable.Range(1, LevelCalculator.MaxLevel).Select(LevelCalculator.TitleFor),
            .. Enum.GetNames<Difficulty>(), .. Enum.GetNames<Rarity>(), .. Enum.GetNames<LeagueTier>(),
        ];

        var missing = texts.OfType<string>().Distinct().Where(t => !SameInBoth.Contains(t) && Danish.Find(t) is null).ToList();

        Assert.True(missing.Count == 0, "Add these to Danish.*.cs:\n" + string.Join('\n', missing));
    }

    [Fact]
    public void Translations_keep_the_placeholders()
    {
        Assert.All(Danish.All, entry => Assert.Equal(Placeholders(entry.Key), Placeholders(entry.Value)));

        static string Placeholders(string text) =>
            string.Join(' ', PlaceholderRegex().Matches(text).Select(m => m.Value).Distinct().Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Every_code_task_is_translated_with_the_same_hints_and_output()
    {
        Challenge[] tasks = [.. ChallengeCatalog.All, .. LessonExerciseCatalog.All, .. WorldTasks.All, .. ProjectCatalog.All.SelectMany(p => p.Steps)];

        Assert.Equal(tasks.Select(t => t.Slug).Order(), TaskTranslations.Danish.Keys.Order());
        Assert.All(tasks, task =>
        {
            var danish = TaskTranslations.Danish[task.Slug];
            Assert.Equal(task.Hints.Count, danish.Hints.Count);
            // Code blocks show input and output, which tests compare exactly, so they must not be translated.
            Assert.Equal(CodeBlocks(task.Description), CodeBlocks(danish.Description));
        });

        static string[] CodeBlocks(string markdown) => [.. CodeBlockRegex().Matches(markdown).Select(m => m.Value)];
    }

    [Fact]
    public void T_translates_formats_and_falls_back()
    {
        using (new UseLanguage("da"))
        {
            Assert.Equal("Trin 2 af 5", Lang.T("Step {0} of {1}", 2, 5));
            Assert.Equal("Sjælden", Lang.T(Rarity.Rare));
            Assert.Equal("No such text", Lang.T("No such text"));
            Assert.Equal("4. december 2026", Lang.LongDate(new DateOnly(2026, 12, 4)));
        }

        using (new UseLanguage("en"))
        {
            Assert.Equal("Step 2 of 5", Lang.T("Step {0} of {1}", 2, 5));
            Assert.Equal("4 December 2026", Lang.LongDate(new DateOnly(2026, 12, 4)));
        }
    }

    [Fact]
    public void Answers_that_are_program_output_are_not_translated()
    {
        using var danish = new UseLanguage("da");

        Assert.Equal("Hej, Python", Lang.T("Hello, Python"));
        Assert.Equal("Hello, Python", Lang.TAnswer("Hello, Python"));
        Assert.Equal("Ingenting", Lang.TAnswer("Nothing"));
    }

    [Fact]
    public void Lint_speaks_Danish()
    {
        using var danish = new UseLanguage("da");
        Assert.StartsWith("Hvad skal dit program udskrive", Lint.Diagnose(null, CodeLanguage.Python), StringComparison.Ordinal);
    }

    /// <summary>
    /// The string literals in the first argument of each <c>T(...)</c> call, so both halves of
    /// <c>T(n == 1 ? "{0} card" : "{0} cards", n)</c> count.
    /// </summary>
    private static IEnumerable<string> TextsIn(string source)
    {
        foreach (Match call in CallRegex().Matches(source))
        {
            var depth = 1;
            for (var i = call.Index + call.Length; i < source.Length && depth > 0; i++)
            {
                switch (source[i])
                {
                    case '"':
                        var end = i + 1;
                        while (source[end] != '"') { end += source[end] == '\\' ? 2 : 1; }
                        yield return SyntaxFactory.ParseToken(source[i..(end + 1)]).ValueText;
                        i = end;
                        break;
                    case '(': depth++; break;
                    case ')': depth--; break;
                    case ',' when depth == 1: depth = 0; break;
                }
            }
        }
    }

    private static string SourceRoot([System.Runtime.CompilerServices.CallerFilePath] string thisFile = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(thisFile)!, "..", "..", "..", "src"));

    [GeneratedRegex(@"\bT\(")]
    private static partial Regex CallRegex();

    [GeneratedRegex(@"\{\d+(:[^}]*)?\}")]
    private static partial Regex PlaceholderRegex();

    [GeneratedRegex("\"([A-Z][^\"]*)\"")]
    private static partial Regex LabelRegex();

    [GeneratedRegex("```.*?```", RegexOptions.Singleline)]
    private static partial Regex CodeBlockRegex();
}
