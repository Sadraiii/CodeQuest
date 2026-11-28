using CodeQuest.Infrastructure;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Sandbox;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Tests.TestSupport;

/// <summary>
/// A migrated, seeded in-memory SQLite database wired up exactly like the app does it. The open
/// connection keeps the in-memory database alive for the lifetime of the test.
/// </summary>
public sealed class TestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection keepAlive;

    private TestDatabase(ServiceProvider services, SqliteConnection keepAlive)
    {
        Services = services;
        this.keepAlive = keepAlive;
    }

    public ServiceProvider Services { get; }

    /// <param name="configure">Registers test replacements before the app's own services (which use TryAdd).</param>
    public static async Task<TestDatabase> CreateAsync(bool demoProgress, TimeProvider time, Action<IServiceCollection>? configure = null)
    {
        var connectionString = $"Data Source=file:codequest-{Guid.NewGuid():N}?mode=memory&cache=shared";
        var keepAlive = new SqliteConnection(connectionString);
        await keepAlive.OpenAsync();

        var collection = new ServiceCollection();
        configure?.Invoke(collection);
        var services = collection
            .AddSingleton(time)
            .AddCodeQuestInfrastructure(connectionString, new SeedOptions { IncludeDemoProgress = demoProgress, TimeProvider = time })
            .AddCodeQuestSandbox(options => options.TimeoutSeconds = 10)
            .BuildServiceProvider();

        var factory = services.GetRequiredService<IDbContextFactory<CodeQuestDbContext>>();
        await using (var db = await factory.CreateDbContextAsync())
        {
            await db.Database.MigrateAsync();
        }

        return new TestDatabase(services, keepAlive);
    }

    public T Get<T>() where T : notnull => Services.GetRequiredService<T>();

    public async ValueTask DisposeAsync()
    {
        await Services.DisposeAsync();
        await keepAlive.DisposeAsync();
    }
}
