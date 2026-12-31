using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using static CodeQuest.Core.Localization.Lang;

namespace CodeQuest.Infrastructure.Data;

/// <summary>
/// Copies the database before an upgrade changes it. The copy is made with SQLite's own backup, because
/// the database uses WAL: recent progress can still be in the -wal file, which a plain file copy misses.
/// Copies go in a "backups" folder beside the database, one per version upgraded from.
/// </summary>
public static class DatabaseBackup
{
    /// <summary>How many older versions' copies are kept.</summary>
    public const int Kept = 5;

    private const string Marker = ".before-upgrade-from-";

    /// <summary>
    /// Applies pending migrations (which also seeds), after copying a database that already exists.
    /// If the copy can't be made, nothing is migrated and the reason is thrown.
    /// </summary>
    public static async Task MigrateWithBackupAsync(this CodeQuestDbContext db, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(db);
        await BackUpBeforeUpgradeAsync(db, cancellationToken);
        await db.Database.MigrateAsync(cancellationToken);
    }

    private static async Task BackUpBeforeUpgradeAsync(CodeQuestDbContext db, CancellationToken ct)
    {
        var source = new SqliteConnectionStringBuilder(db.Database.GetConnectionString());
        var path = source.DataSource;
        var inMemory = source.Mode == SqliteOpenMode.Memory || path == ":memory:" || path.Contains("mode=memory", StringComparison.Ordinal);
        // Asking first: querying a database that isn't there would create it without EF's settings (WAL).
        if (inMemory || !File.Exists(path)) { return; }

        var applied = (await db.Database.GetAppliedMigrationsAsync(ct)).LastOrDefault();
        if (applied is null || !(await db.Database.GetPendingMigrationsAsync(ct)).Any()) { return; }

        var folder = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!, "backups");
        var name = Path.GetFileNameWithoutExtension(path);
        var target = Path.Combine(folder, $"{name}{Marker}{applied}.db");
        var unfinished = target + ".partial";

        try
        {
            Directory.CreateDirectory(folder);
            File.Delete(unfinished);
            Copy(source, unfinished);
            // Only a finished copy gets the real name.
            File.Move(unfinished, target, overwrite: true);
        }
        catch (Exception error) when (error is SqliteException or IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException(
                T("CodeQuest couldn't back up your progress, so it did not upgrade the database. Nothing was changed. Reason: {0}", error.Message), error);
        }

        // Migration names start with their date, so ordering by name is ordering by age. The copy just made
        // is never pruned, even when it is of an older version than all the others (an old save put back).
        var others = Directory.GetFiles(folder, $"{name}{Marker}*.db").Where(file => file != target);
        foreach (var old in others.OrderDescending(StringComparer.Ordinal).Skip(Kept - 1))
        {
            File.Delete(old);
        }
    }

    private static void Copy(SqliteConnectionStringBuilder source, string target)
    {
        using var from = new SqliteConnection(new SqliteConnectionStringBuilder(source.ToString()) { Pooling = false }.ToString());
        using var to = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = target, Pooling = false }.ToString());
        from.Open();
        to.Open();
        from.BackupDatabase(to);
    }
}
