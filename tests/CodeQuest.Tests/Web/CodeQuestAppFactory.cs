using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CodeQuest.Tests.Web;

/// <summary>Hosts the real app against a throwaway SQLite file with demo progress switched on.</summary>
public sealed class CodeQuestAppFactory : WebApplicationFactory<Program>
{
    private readonly string databasePath = Path.Combine(Path.GetTempPath(), $"codequest-tests-{Guid.NewGuid():N}.db");

    public string DatabasePath => databasePath;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:CodeQuest", $"Data Source={databasePath};Pooling=False");
        builder.UseSetting("CodeQuest:DemoProgress", "true");
        builder.UseSetting("CodeQuest:LearnerName", "Test Hero");
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        foreach (var suffix in new[] { "", "-shm", "-wal" })
        {
            File.Delete(databasePath + suffix);
        }
    }
}
