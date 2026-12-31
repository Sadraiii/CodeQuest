using CodeQuest.Infrastructure.Data;
using CodeQuest.Tests.TestSupport;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Tests.Infrastructure;

public sealed class DatabaseBackupTests
{
    private const string Older = "20261130215136_GemsAndChests";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Upgrading_copies_the_database_first_and_the_copy_holds_the_same_progress()
    {
        await using var old = new OldDatabase();
        await old.CreateAtAsync(Older);

        // A version of the app is still open and its latest progress is only in the -wal file.
        await using var writer = new SqliteConnection($"Data Source={old.Path};Pooling=False");
        await writer.OpenAsync(Ct);
        await using (var command = writer.CreateCommand())
        {
            command.CommandText = """PRAGMA wal_autocheckpoint = 0; UPDATE "Learners" SET "TotalXp" = 700;""";
            await command.ExecuteNonQueryAsync(Ct);
        }

        await using (var db = await old.AppContextAsync())
        {
            await db.MigrateWithBackupAsync(Ct);
        }

        var copy = Assert.Single(Directory.GetFiles(old.Backups));
        Assert.EndsWith($"codequest.before-upgrade-from-{Older}.db", copy);
        await using var backup = OldDatabase.Plain(copy);
        Assert.Equal(Older, (await backup.Database.GetAppliedMigrationsAsync(Ct)).Last());
        Assert.Equal(700, await backup.Database.SqlQueryRaw<int>("""SELECT "TotalXp" AS "Value" FROM "Learners" """).SingleAsync(Ct));

        // Restoring it is putting it back and starting the app: it upgrades with the same progress.
        await writer.CloseAsync();
        await using var restored = new OldDatabase();
        File.Copy(copy, restored.Path);
        await using var upgraded = await restored.AppContextAsync();
        await upgraded.MigrateWithBackupAsync(Ct);
        var learner = await upgraded.Learners.SingleAsync(Ct);
        Assert.Equal(("Ada", 700, 9), (learner.DisplayName, learner.TotalXp, learner.LongestStreak));
    }

    [Fact]
    public async Task No_copy_is_made_for_a_new_or_up_to_date_database()
    {
        await using var fresh = new OldDatabase();
        for (var start = 0; start < 2; start++)
        {
            await using var db = await fresh.AppContextAsync();
            await db.MigrateWithBackupAsync(Ct);
        }

        Assert.False(Directory.Exists(fresh.Backups));
    }

    [Fact]
    public async Task Nothing_is_migrated_when_the_copy_cannot_be_made()
    {
        await using var old = new OldDatabase();
        await old.CreateAtAsync(Older);
        File.WriteAllText(old.Backups, "a file where the folder should be");

        await using var db = await old.AppContextAsync();
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => db.MigrateWithBackupAsync(Ct));

        Assert.Contains("did not upgrade", error.Message);
        Assert.Equal(Older, (await db.Database.GetAppliedMigrationsAsync(Ct)).Last());
    }

    [Fact]
    public async Task Only_the_newest_copies_are_kept()
    {
        await using var old = new OldDatabase();
        await old.CreateAtAsync(Older);
        Directory.CreateDirectory(old.Backups);
        for (var year = 2010; year < 2020; year++)
        {
            File.WriteAllText(Path.Combine(old.Backups, $"codequest.before-upgrade-from-{year}0101000000_Old.db"), "");
        }

        await using var db = await old.AppContextAsync();
        await db.MigrateWithBackupAsync(Ct);

        var left = Directory.GetFiles(old.Backups).Select(Path.GetFileName).Order().ToList();
        Assert.Equal(DatabaseBackup.Kept, left.Count);
        Assert.Contains($"codequest.before-upgrade-from-{Older}.db", left);
        Assert.DoesNotContain("codequest.before-upgrade-from-20150101000000_Old.db", left);
    }

    [Fact]
    public async Task The_copy_just_made_is_kept_even_when_it_is_the_oldest_version()
    {
        await using var old = new OldDatabase();
        await old.CreateAtAsync(Older);
        Directory.CreateDirectory(old.Backups);
        for (var year = 2040; year < 2040 + DatabaseBackup.Kept; year++)
        {
            File.WriteAllText(Path.Combine(old.Backups, $"codequest.before-upgrade-from-{year}0101000000_Newer.db"), "");
        }

        await using var db = await old.AppContextAsync();
        await db.MigrateWithBackupAsync(Ct);

        var left = Directory.GetFiles(old.Backups).Select(Path.GetFileName).ToList();
        Assert.Equal(DatabaseBackup.Kept, left.Count);
        Assert.Contains($"codequest.before-upgrade-from-{Older}.db", left);
    }
}
