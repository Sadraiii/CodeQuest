using CodeQuest.Core.Coding;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Sandbox;

public static class DependencyInjection
{
    public static IServiceCollection AddCodeQuestSandbox(this IServiceCollection services, Action<SandboxOptions>? configure = null)
    {
        var builder = services.AddOptions<SandboxOptions>();
        if (configure is not null)
        {
            builder.Configure(configure);
        }

        services.AddSingleton<ICodeRunner, CodeRunner>();
        return services;
    }
}
