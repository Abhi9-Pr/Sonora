using Microsoft.Extensions.DependencyInjection;
using Sonora.Api.Http;

namespace Sonora.Api.Hosting;

public static class CorsExtensions
{
    public const string PolicyName = "Sonora";

    public static IServiceCollection AddSonoraCors(this IServiceCollection services, IHostEnvironment environment, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                if (environment.IsDevelopment())
                {
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                    return;
                }

                policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
            });
        });

        return services;
    }
}
