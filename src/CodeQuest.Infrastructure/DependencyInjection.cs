using CodeQuest.Core.Dashboard;
using CodeQuest.Core.Backup;
using CodeQuest.Core.Coding;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Core.Phone;
using CodeQuest.Core.Tracks;
using CodeQuest.Core.World;
using CodeQuest.Infrastructure.Content;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CodeQuest.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registers the SQLite database, seeding and the read services used by the UI and API.</summary>
    public static IServiceCollection AddCodeQuestInfrastructure(
        this IServiceCollection services, string connectionString, SeedOptions seedOptions)
    {
        ArgumentNullException.ThrowIfNull(seedOptions);

        services.TryAddSingleton(TimeProvider.System);

        // Blazor Server components are long-lived, so they ask a factory for short-lived contexts
        // instead of holding one scoped DbContext for the whole circuit.
        services.AddDbContextFactory<CodeQuestDbContext>((provider, options) => options
            .UseSqlite(connectionString)
            .AddInterceptors(new ChangeStamp(provider.GetRequiredService<TimeProvider>()))
            .UseSeeding((context, _) => DatabaseSeeder.Seed(context, seedOptions))
            .UseAsyncSeeding((context, _, ct) => DatabaseSeeder.SeedAsync(context, seedOptions, ct)));

        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<ITrackService, TrackService>();
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IHeroService, HeroService>();
        services.AddScoped<IWorldService, WorldService>();
        services.AddScoped<ILearningService, LearningService>();
        services.AddScoped<IInsightsService, InsightsService>();
        services.AddScoped<IChallengeService, ChallengeService>();
        services.AddScoped<IRecordsService, RecordsService>();
        services.AddScoped<IBackupService, BackupService>();
        services.AddScoped<IPhoneStateService, PhoneStateService>();
        services.AddScoped<ICodeLibraryService, CodeLibraryService>();
        services.TryAddSingleton<ILessonContentProvider, EmbeddedLessonContentProvider>();
        return services;
    }
}
