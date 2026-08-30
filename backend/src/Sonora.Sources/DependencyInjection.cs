using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Sonora.Application.Search;
using Sonora.Application.Streaming;
using Sonora.Sources.Abstractions;
using Sonora.Sources.Audius;
using Sonora.Sources.Catalog;
using Sonora.Sources.Health;
using Sonora.Sources.Registry;

namespace Sonora.Sources;

public static class DependencyInjection
{
    public static IServiceCollection AddSources(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton<IMusicSourceRegistry, MusicSourceRegistry>();
        services.AddSingleton<MusicSourceCatalog>();
        services.AddSingleton<IMusicSourceCatalog>(provider => provider.GetRequiredService<MusicSourceCatalog>());
        services.AddSingleton<IStreamSourceCatalog>(provider => provider.GetRequiredService<MusicSourceCatalog>());
        services.AddSingleton<ISourceCircuitProbe, AudiusCircuitProbe>();
        services.AddSingleton<ISourceHealth, SourceHealth>();
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IAudiusNodeSelector, RandomAudiusNodeSelector>();
        services.AddOptions<AudiusOptions>()
            .Bind(configuration.GetSection(AudiusOptions.SectionName))
            .PostConfigure(options =>
            {
                if (string.IsNullOrWhiteSpace(options.AppName))
                {
                    options.AppName = "Sonora";
                }

                if (string.IsNullOrWhiteSpace(options.ApiKey))
                {
                    options.ApiKey = configuration["Audius:ApiKey"];
                }
            });

        var audius = configuration.GetSection(AudiusOptions.SectionName).Get<AudiusOptions>() ?? new AudiusOptions();
        if (audius.Enabled)
        {
            services.AddHttpClient<AudiusMusicSource>(client =>
                {
                    client.Timeout = TimeSpan.FromSeconds(30);
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("Sonora/1.0");
                })
                .AddPolicyHandler(AudiusHttpPolicies.RetryAndCircuitBreaker());
            services.AddSingleton<IMusicSource>(provider => provider.GetRequiredService<AudiusMusicSource>());
        }

        return services;
    }
}
