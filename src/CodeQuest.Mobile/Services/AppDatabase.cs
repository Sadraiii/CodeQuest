using CodeQuest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Mobile.Services;

/// <summary>Applies migrations (which also seeds) once, off the UI thread, so the app can show itself meanwhile.</summary>
public sealed class AppDatabase(IDbContextFactory<CodeQuestDbContext> factory)
{
    private Task? ready;

    public Task Ready => ready ??= Task.Run(async () =>
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.MigrateAsSoleOwnerAsync();
    });
}
