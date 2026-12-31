using CodeQuest.Core.Coding;
using CodeQuest.Infrastructure;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Mobile.Shell;
using CodeQuest.Web.Game;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Mobile.Services;

public static class MobileServices
{
    /// <summary>What Program.cs registers in the web app, with a JavaScript code runner instead of processes.</summary>
    public static IServiceCollection AddCodeQuestMobile(this IServiceCollection services, string databasePath)
    {
        services.AddCodeQuestInfrastructure(
            new SqliteConnectionStringBuilder { DataSource = databasePath }.ToString(),
            new SeedOptions { LearnerName = "Adventurer" });
        services.AddSingleton<AppDatabase>();
        services.AddScoped<ICodeRunner, JsCodeRunner>();
        services.AddScoped<ToastService>();
        services.AddScoped<PlayerState>();
        services.AddSingleton<PhoneSync>();
        services.AddSingleton(new SettingsSection(typeof(RemindersSection)));
        return services;
    }
}
