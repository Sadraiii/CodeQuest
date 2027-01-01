using System.Text;
using System.Text.Json;
using CodeQuest.Core.Backup;
using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Infrastructure.Services;
using CodeQuest.Tests.TestSupport;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public sealed class BackupFileTests : IDisposable
{
    private static readonly FixedTimeProvider Clock = new(new DateTimeOffset(2026, 12, 31, 15, 0, 0, TimeSpan.Zero));
    private static readonly BrowserState Browser = new("dark", new Dictionary<string, string> { ["codequest:draft:python-loops"] = "print('æøå')\n" });

    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("codequest-");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose() => folder.Delete(recursive: true);

    private sealed class Contexts(string path) : IDbContextFactory<CodeQuestDbContext>
    {
        public CodeQuestDbContext CreateDbContext() => OldDatabase.Plain(path);
    }

    /// <summary>A database file, because what a restore replaces is kept beside it.</summary>
    private async Task<(BackupService Service, Contexts Contexts)> DeviceAsync(string name, bool demo)
    {
        var contexts = new Contexts(Path.Combine(folder.FullName, name, "codequest.db"));
        Directory.CreateDirectory(Path.Combine(folder.FullName, name));
        await using var db = contexts.CreateDbContext();
        await db.Database.MigrateAsync(Ct);
        await DatabaseSeeder.SeedAsync(db, new SeedOptions { LearnerName = name, IncludeDemoProgress = demo, TimeProvider = Clock }, Ct);
        return (new BackupService(contexts, Clock), contexts);
    }

    /// <summary>Demo progress, plus a row in every table that it leaves empty.</summary>
    private async Task<(BackupService Service, Contexts Contexts)> FullDeviceAsync()
    {
        var device = await DeviceAsync("Ada", demo: true);
        await using var db = device.Contexts.CreateDbContext();
        var me = await db.Learners.SingleAsync(Ct);
        var at = new DateTime(2026, 12, 30, 9, 8, 7, DateTimeKind.Utc).AddTicks(1234567);
        var title = await db.Items.FirstAsync(i => i.Kind == ItemKind.Title, Ct);
        if (!await db.Inventory.AnyAsync(i => i.ItemId == title.Id, Ct)) { db.Inventory.Add(new InventoryItem { LearnerId = me.Id, ItemId = title.Id, AcquiredAtUtc = at }); }
        if (me.Class == HeroClass.None) { me.Class = HeroClass.CodeMage; }
        db.Equipment.RemoveRange(db.Equipment);
        await db.SaveChangesAsync(Ct);
        db.Equipment.Add(new Equipment { LearnerId = me.Id, Slot = EquipmentSlot.Title, ItemId = title.Id });
        db.Equipment.Add(new Equipment { LearnerId = me.Id, HeroClass = HeroClass.CodeMage, Slot = EquipmentSlot.Hair, Key = "curls" });
        me.ResetAtUtc = at;
        var lesson = await db.Lessons.OrderByDescending(l => l.Id).FirstAsync(Ct);
        db.LessonProgress.Add(new LessonProgress { LearnerId = me.Id, LessonId = lesson.Id, Step = 2, TrialMisses = 1, UpdatedAtUtc = at });
        db.SavedLessons.Add(new SavedLesson { LearnerId = me.Id, TrackSlug = "python", LessonSlug = "loops", SavedAtUtc = at });
        db.Placements.Add(new Placement { LearnerId = me.Id, TrackSlug = "python", LessonSlug = "loops", TakenAtUtc = at });
        db.ChallengeProgress.Add(new ChallengeProgress { LearnerId = me.Id, ChallengeSlug = "test-task", FailedSubmissions = 2, HintsRevealed = 1, SolutionRevealed = true, CompletedAtUtc = at, XpEarned = 7 });
        db.BossVictories.Add(new BossVictory { LearnerId = me.Id, BossId = (await db.Bosses.FirstAsync(Ct)).Id, DefeatedAtUtc = at, HeartsLeft = 2 });
        db.QuestClaims.Add(new QuestClaim { LearnerId = me.Id, QuestId = (await db.Quests.OrderBy(q => q.Id).LastAsync(Ct)).Id, ClaimedOn = new(2026, 12, 29), ClaimedAtUtc = at });
        db.ChestClaims.Add(new ChestClaim { LearnerId = me.Id, TrackId = lesson.TrackId, Chapter = 9, OpenedAtUtc = at });
        db.Certificates.Add(new IssuedCertificate { LearnerId = me.Id, CertificateId = "CQ-TEST", TrackSlug = "test", LearnerName = "Ada", EarnedOn = new(2026, 12, 30), IssuedAtUtc = at, LessonSlugs = ["a", "b"], CodeTasksPassed = 3, BossSlug = "boss", XpEarned = 9 });
        db.Attempts.Add(new AnswerAttempt { LearnerId = me.Id, Kind = AttemptKind.CodeTask, ContentKey = "test-task", Correct = true, Code = "print(\"</script>\")", AtUtc = at });
        db.CodeDrafts.Add(new CodeDraft { LearnerId = me.Id, Key = "python-loops", Content = "for i in", UpdatedAtUtc = at });
        db.CodeSnippets.Add(new CodeSnippet { LearnerId = me.Id, Name = "Mine", Language = CodeLanguage.CSharp, Code = "var x = 1;" });
        await db.SaveChangesAsync(Ct);
        return device;
    }

    private static string Json(BackupFile file) => Encoding.UTF8.GetString(BackupFormat.Write(file));

    [Fact]
    public async Task Everything_moves_to_another_device()
    {
        var (from, contexts) = await FullDeviceAsync();
        var (to, _) = await DeviceAsync("Phone", demo: false);
        var saved = await from.CreateAsync(Browser, Ct);

        // Every list has something in it, so the comparison below means something.
        foreach (var list in JsonDocument.Parse(Json(saved)).RootElement.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.Array))
        {
            Assert.True(list.Value.GetArrayLength() > 0, list.Name);
        }

        await to.RestoreAsync(BackupFormat.Read(BackupFormat.Write(saved)), BrowserState.Empty, Ct);

        Assert.Equal(Json(saved), Json(await to.CreateAsync(Browser, Ct)));
        Assert.Null(await to.GetReplacedAsync(Ct)); // there was no hero yet, so nothing to go back to
        Assert.Equal(0, (await to.SummariseAsync(saved, Ct)).Unknown);
    }

    /// <summary>A new table with something of the learner's in it must go in the backup too.</summary>
    [Fact]
    public async Task Every_table_that_belongs_to_the_learner_is_in_the_backup()
    {
        var (_, contexts) = await DeviceAsync("Ada", demo: false);
        await using var db = contexts.CreateDbContext();

        var tables = db.Model.GetEntityTypes().Where(e => e.FindProperty("LearnerId") is not null).Select(e => e.ClrType.Name).Order();

        Assert.Equal(
            ["AnswerAttempt", "BossVictory", "ChallengeProgress", "ChestClaim", "CodeDraft", "CodeSnippet", "Equipment", "InventoryItem", "IssuedCertificate", "LearnerAchievement",
                "LessonCompletion", "LessonProgress", "Placement", "QuestClaim", "ReviewCard", "RewardEntry", "SavedLesson"], tables);
        Assert.Equal(
            ["Class", "CreatedAtUtc", "CurrentStreak", "DisplayName", "EquippedFrameId", "EquippedTitleId", "Gems", "Gold", "Id", "LastActiveOn",
                "LongestStreak", "ResetAtUtc", "StreakFreezes", "TotalXp", "UpdatedAtUtc"],
            db.Model.FindEntityType(typeof(Learner))!.GetProperties().Select(p => p.Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task The_progress_that_was_replaced_can_be_put_back()
    {
        var (phone, _) = await FullDeviceAsync();
        var before = await phone.CreateAsync(Browser, Ct);
        var (other, _) = await DeviceAsync("Other", demo: true);
        var file = await other.CreateAsync(BrowserState.Empty, Ct);

        await phone.RestoreAsync(file, Browser, Ct);
        Assert.Equal(Json(file), Json(await phone.CreateAsync(BrowserState.Empty, Ct)));

        var replaced = await phone.GetReplacedAsync(Ct);
        Assert.Equal(Json(before), Json(replaced!));
        await phone.RestoreAsync(replaced!, BrowserState.Empty, Ct);

        Assert.Equal(Json(before), Json(await phone.CreateAsync(Browser, Ct)));
        Assert.Equal(Json(file), Json((await phone.GetReplacedAsync(Ct))!)); // and back again
    }

    [Fact]
    public async Task Nothing_changes_when_the_old_progress_cannot_be_kept()
    {
        var (phone, _) = await FullDeviceAsync();
        var (other, _) = await DeviceAsync("Other", demo: false);
        var before = Json(await phone.CreateAsync(Browser, Ct));
        await File.WriteAllTextAsync(Path.Combine(folder.FullName, "Ada", "backups"), "a file where the folder should be", Ct);

        await Assert.ThrowsAsync<BackupException>(async () => await phone.RestoreAsync(await other.CreateAsync(Browser, Ct), Browser, Ct));

        Assert.Equal(before, Json(await phone.CreateAsync(Browser, Ct)));
    }

    [Fact]
    public async Task Repeats_and_unknown_content_do_not_stop_a_restore()
    {
        var (from, _) = await FullDeviceAsync();
        var (to, _) = await DeviceAsync("Phone", demo: false);
        var saved = await from.CreateAsync(Browser, Ct);
        var odd = saved with
        {
            Lessons = [.. saved.Lessons, .. saved.Lessons, saved.Lessons[0] with { Lesson = "from-the-future" }],
            Rewards = [.. saved.Rewards, .. saved.Rewards],
            Items = [new("no-such-item", saved.SavedAtUtc)],
        };

        Assert.Equal(2, (await to.SummariseAsync(odd, Ct)).Unknown);
        await to.RestoreAsync(odd, BrowserState.Empty, Ct);

        var now = await to.CreateAsync(Browser, Ct);
        Assert.Equal(saved.Lessons, now.Lessons);
        Assert.Equal(saved.Rewards, now.Rewards);
        Assert.Null(now.Hero.Title); // not owned according to the file
    }

    [Fact]
    public async Task Files_that_are_not_sound_are_refused()
    {
        var (device, _) = await FullDeviceAsync();
        var saved = await device.CreateAsync(Browser, Ct);
        var json = Json(saved);

        string[] bad =
        [
            "", "hello", "[]", "{}", "null", "{\"format\":\"other\",\"version\":1}",
            json[..(json.Length / 2)],
            json.Replace("\"version\": 1", "\"version\": 2", StringComparison.Ordinal),
            json.Replace("\"version\": 1", "\"version\": 0", StringComparison.Ordinal),
            Json(saved with { Hero = saved.Hero with { Gold = -1 } }),
            Json(saved with { Hero = saved.Hero with { Name = new string('x', 65) } }),
            Json(saved with { ReviewCards = [saved.ReviewCards[0] with { Box = ReviewRules.MaxBox + 1 }] }),
            json.Replace("\"rewards\"", "\"other\"", StringComparison.Ordinal),
            System.Text.RegularExpressions.Regex.Replace(json, "\"lessons\": \\[\\s*\\{", "\"lessons\": [null, {"),
        ];

        Assert.All(bad, text => Assert.Throws<BackupException>(() => BackupFormat.Read(Encoding.UTF8.GetBytes(text))));
        Assert.Contains("newer version", Assert.Throws<BackupException>(() => BackupFormat.Read(Encoding.UTF8.GetBytes(bad[7]))).Message, StringComparison.Ordinal);
    }
}
