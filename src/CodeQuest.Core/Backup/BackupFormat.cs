using System.Text.Json;
using System.Text.Json.Serialization;
using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Core.Backup;

/// <summary>Turns a backup into JSON and back. A file can come from anywhere, so nothing in it is trusted.</summary>
public static class BackupFormat
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) },
    };

    public static byte[] Write(BackupFile file) => JsonSerializer.SerializeToUtf8Bytes(file, Options);

    /// <exception cref="BackupException">It isn't a backup, is damaged, or is from a newer version.</exception>
    public static BackupFile Read(ReadOnlySpan<byte> json)
    {
        try
        {
            // The version first: a newer file may not fit the rest.
            var header = JsonSerializer.Deserialize<Header>(json, Options);
            if (header?.Format != BackupFile.FormatName) { throw new BackupException(T("This isn't a CodeQuest backup file.")); }
            if (header.Version > BackupFile.CurrentVersion)
            {
                throw new BackupException(T("This backup is from a newer version of CodeQuest. Update CodeQuest here first."));
            }

            var file = JsonSerializer.Deserialize<BackupFile>(json, Options);
            return file is not null && IsSound(file) ? file : throw Damaged(null);
        }
        catch (JsonException error)
        {
            throw Damaged(error);
        }
    }

    /// <summary>Reads what <c>collect</c> in js/backup.js returns.</summary>
    public static BrowserState ReadBrowser(ReadOnlySpan<byte> json) => JsonSerializer.Deserialize<BrowserState>(json, Options) ?? BrowserState.Empty;

    private sealed record Header(string? Format = null, int Version = 0);

    private static BackupException Damaged(Exception? cause) =>
        new(T("This file is damaged or isn't a CodeQuest backup file. Nothing was changed."), cause!);

    /// <summary>Only values the app itself could have written.</summary>
    private static bool IsSound(BackupFile f) =>
        f.Version > 0
        && f.Hero is var h && Text(h.Name, 64) && Enum.IsDefined(h.Class)
        && NotNegative(h.Xp, h.Gold, h.Gems, h.StreakFreezes, h.CurrentStreak, h.LongestStreak)
        && Each(f.Lessons, l => Text(l.Track, 64) && Text(l.Lesson, 96) && NotNegative(l.Xp))
        && Each(f.LessonSteps, s => Text(s.Track, 64) && Text(s.Lesson, 96) && NotNegative(s.Step, s.TrialMisses))
        && Each(f.SavedLessons, s => Text(s.Track, 64) && Text(s.Lesson, 64))
        && Each(f.ReviewCards, c => Text(c.Track, 64) && Text(c.Lesson, 96) && c.Box >= 1 && c.Box <= ReviewRules.MaxBox && NotNegative(c.TimesReviewed, c.TimesCorrect))
        && Each(f.CodeTasks, t => Text(t.Slug, 80) && NotNegative(t.FailedSubmissions, t.HintsRevealed, t.Xp))
        && Each(f.Bosses, b => Text(b.Slug, 64) && NotNegative(b.HeartsLeft))
        && Each(f.Items, i => Text(i.Slug, 64))
        && Each(f.Achievements, a => Text(a.Slug, 64))
        && Each(f.Quests, q => Text(q.Slug, 64))
        && Each(f.Chests, c => Text(c.Track, 64) && c.Chapter > 0)
        && Each(f.Rewards, r => Enum.IsDefined(r.Source) && r.Description.Length <= 160 && (r.SourceKey?.Length ?? 0) <= 160)
        && Each(f.Certificates, c => Text(c.Id, 32) && Text(c.Track, 64) && Text(c.LearnerName, 64) && Text(c.Boss, 64)
            && c.Lessons.All(l => Text(l, 96)) && NotNegative(c.CodeTasksPassed, c.Xp))
        && Each(f.Answers, a => Enum.IsDefined(a.Kind) && Text(a.Key, 192))
        && Each(f.Drafts, d => Text(d.Key, 96) && d.Content.Length <= ICodeLibraryService.MaxCodeLength)
        && Each(f.Snippets, s => Text(s.Name, ICodeLibraryService.MaxNameLength) && Enum.IsDefined(s.Language) && s.Code.Length <= ICodeLibraryService.MaxCodeLength)
        && (f.Looks is null || Each(f.Looks, l => Enum.IsDefined(l.Class) && Enum.IsDefined(l.Slot) && Text(l.Id, 64)))
        && Each(f.Placements ?? [], p => Text(p.Track, 64) && Text(p.Lesson, 64))
        && f.Browser.Drafts.All(d => d.Value is not null);

    private static bool Each<T>(IReadOnlyList<T> items, Func<T, bool> sound) => items.All(i => i is not null && sound(i));

    private static bool Text(string? value, int max) => !string.IsNullOrWhiteSpace(value) && value.Length <= max;

    private static bool NotNegative(params ReadOnlySpan<int> values)
    {
        foreach (var value in values) { if (value < 0) { return false; } }
        return true;
    }
}
