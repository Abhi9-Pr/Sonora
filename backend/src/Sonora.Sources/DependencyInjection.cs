using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sonora.Sources.Abstractions;
using Sonora.Sources.Registry;

namespace Sonora.Sources;

public static class DependencyInjection
{
    public static IServiceCollection AddSources(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton<IMusicSourceRegistry, MusicSourceRegistry>();
        return services;
    }
}
