using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Data;

public static class SingleProcessMigration
{
    /// <summary>
    /// Applies migrations for an app that is the only user of its database, such as the phone app.
    /// EF Core's SQLite lock is a row in __EFMigrationsLock. If the app is killed while migrating, the row
    /// stays and every later MigrateAsync waits for it forever, so a leftover row is removed first.
    /// Never call this where two processes may migrate the same database.
    /// </summary>
    public static async Task MigrateAsSoleOwnerAsync(this CodeQuestDbContext db, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(db);

        // Asking first: querying a database that isn't there would create it without EF's settings (WAL).
        if (await db.Database.CanConnectAsync(cancellationToken))
        {
            var lockTables = await db.Database
                .SqlQueryRaw<int>("""SELECT COUNT(*) AS "Value" FROM sqlite_master WHERE type = 'table' AND name = '__EFMigrationsLock'""")
                .SingleAsync(cancellationToken);
            if (lockTables > 0)
            {
                await db.Database.ExecuteSqlRawAsync("""DELETE FROM "__EFMigrationsLock" """, cancellationToken);
            }
        }

        await db.MigrateWithBackupAsync(cancellationToken);
    }
}
