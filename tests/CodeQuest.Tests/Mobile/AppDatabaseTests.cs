using CodeQuest.Infrastructure;
using CodeQuest.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Tests.Mobile;

public sealed class AppDatabaseTests : IDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("codequest-");

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_migration_lock_left_by_a_killed_app_does_not_hang_the_next_start()
    {
        await using var services = new ServiceCollection()
            .AddCodeQuestInfrastructure(
                new SqliteConnectionStringBuilder { DataSource = Path.Combine(folder.FullName, "codequest.db"), Pooling = false }.ToString(),
                new SeedOptions())
            .BuildServiceProvider();
        var factory = services.GetRequiredService<IDbContextFactory<CodeQuestDbContext>>();

        // The first start: no database yet.
        await using (var db = await factory.CreateDbContextAsync(Ct))
        {
            await db.MigrateAsSoleOwnerAsync(Ct);
            await db.Database.ExecuteSqlRawAsync(
                """INSERT INTO "__EFMigrationsLock" ("Id", "Timestamp") VALUES (1, '2026-01-01 00:00:00')""", Ct);
        }

        await using (var db = await factory.CreateDbContextAsync(Ct))
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(Ct);
            limit.CancelAfter(TimeSpan.FromSeconds(30));
            await db.MigrateAsSoleOwnerAsync(limit.Token);

            Assert.Empty(await db.Database.GetPendingMigrationsAsync(Ct));
            Assert.Equal("wal", await db.Database.SqlQueryRaw<string>("SELECT journal_mode AS \"Value\" FROM pragma_journal_mode").SingleAsync(Ct));
        }
    }

    public void Dispose() => folder.Delete(recursive: true);
}
