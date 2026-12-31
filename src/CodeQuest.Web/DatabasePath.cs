using CodeQuest.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Web;

internal static class DatabasePath
{
    private const string DefaultConnectionString = "Data Source=App_Data/codequest.db";

    /// <summary>
    /// Makes a relative SQLite file path relative to the app's content root (not the shell's current
    /// directory), and makes sure its folder exists.
    /// </summary>
    public static string Resolve(string? connectionString, string contentRoot)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString ?? DefaultConnectionString);
        var isFile = builder.Mode != SqliteOpenMode.Memory
            && !string.IsNullOrEmpty(builder.DataSource)
            && builder.DataSource != ":memory:";

        if (isFile && !Path.IsPathRooted(builder.DataSource))
        {
            builder.DataSource = Path.Combine(contentRoot, builder.DataSource);
        }

        if (isFile && Path.GetDirectoryName(builder.DataSource) is { Length: > 0 } directory)
        {
            Directory.CreateDirectory(directory);
        }

        return builder.ToString();
    }

    /// <summary>Applies pending migrations (which also runs seeding) before the app starts serving.</summary>
    public static async Task MigrateDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<CodeQuestDbContext>>();
        await using var db = await factory.CreateDbContextAsync();
        await db.MigrateWithBackupAsync();
    }
}
