using CodeQuest.Infrastructure;
using CodeQuest.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Tests.TestSupport;

/// <summary>A database file as an earlier version of CodeQuest left it, with progress in it.</summary>
public sealed class OldDatabase : IAsyncDisposable
{
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("codequest-");
    private ServiceProvider? app;

    public string Path => System.IO.Path.Combine(folder.FullName, "codequest.db");

    public string Backups => System.IO.Path.Combine(folder.FullName, "backups");

    private static string ConnectionString(string path) =>
        new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString();

    /// <summary>A context without seeding, because the seeder only knows the current schema.</summary>
    public static CodeQuestDbContext Plain(string path) =>
        new(new DbContextOptionsBuilder<CodeQuestDbContext>().UseSqlite(ConnectionString(path)).Options);

    /// <summary>Creates the schema as it was after <paramref name="migration"/>, then adds a learner who has played.</summary>
    public async Task CreateAtAsync(string migration)
    {
        await using var db = Plain(Path);
        await db.GetService<IMigrator>().MigrateAsync(migration);
        await InsertAsync(db, "Learners", new()
        {
            ["Id"] = 1, ["DisplayName"] = "Ada", ["TotalXp"] = 450, ["CurrentStreak"] = 3, ["LongestStreak"] = 9,
            ["CreatedAtUtc"] = "2026-11-28 12:00:00",
        });
    }

    /// <summary>
    /// Inserts a row into an old schema: columns that version doesn't have are skipped, and required ones
    /// that aren't given get 0, or a new id where each row has its own.
    /// </summary>
    public static async Task InsertAsync(CodeQuestDbContext db, string table, Dictionary<string, object> values)
    {
        var columns = await db.Database.SqlQuery<string>(
            $"""SELECT "name" || ':' || "notnull" || ':' || "pk" AS "Value" FROM pragma_table_info({table})""").ToListAsync();
        var row = new List<(string Column, object Value)>();
        foreach (var column in columns.Select(c => c.Split(':')))
        {
            if (values.TryGetValue(column[0], out var value)) { row.Add((column[0], value)); }
            else if (column[1] == "1" && column[2] == "0") { row.Add((column[0], column[0] == "GlobalId" ? Guid.NewGuid() : 0)); }
        }

        var names = string.Join(", ", row.Select(r => $"\"{r.Column}\""));
        var slots = string.Join(", ", row.Select((_, i) => $"{{{i}}}"));
#pragma warning disable EF1002 // table and column names come from the schema, values are parameters
        await db.Database.ExecuteSqlRawAsync($"INSERT INTO \"{table}\" ({names}) VALUES ({slots})", row.Select(r => r.Value));
#pragma warning restore EF1002
    }

    /// <summary>The app's own services on this file, as a new version would start it.</summary>
    public async Task<CodeQuestDbContext> AppContextAsync(TimeProvider? time = null)
    {
        app ??= new ServiceCollection()
            .AddSingleton(time ?? TimeProvider.System)
            .AddCodeQuestInfrastructure(ConnectionString(Path), new SeedOptions { TimeProvider = time ?? TimeProvider.System })
            .BuildServiceProvider();
        return await app.GetRequiredService<IDbContextFactory<CodeQuestDbContext>>().CreateDbContextAsync();
    }

    public IServiceProvider Services => app ?? throw new InvalidOperationException("Call AppContextAsync first.");

    public async ValueTask DisposeAsync()
    {
        if (app is not null) { await app.DisposeAsync(); }
        folder.Delete(recursive: true);
    }
}
