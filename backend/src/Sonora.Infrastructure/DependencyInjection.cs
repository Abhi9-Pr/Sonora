using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pgvector.EntityFrameworkCore;
using Sonora.Application.Auth;
using Sonora.Application.Library;
using Sonora.Application.Playlists;
using Sonora.Application.Common.Caching;
using Sonora.Application.Search;
using Sonora.Application.Streaming;
using Sonora.Infrastructure.Auth;
using Sonora.Infrastructure.Caching;
using Sonora.Infrastructure.Persistence;
using StackExchange.Redis;

namespace Sonora.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Connection string 'Postgres' is not configured.");

        services.AddDbContext<SonoraDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.UseVector()));

        var redis = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = ConfigurationOptions.Parse(redis);
            options.AbortOnConnectFail = false;
            return ConnectionMultiplexer.Connect(options);
        });
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<ICacheService, RedisCacheService>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IRefreshTokenService, RandomRefreshTokenService>();
        services.AddSingleton<IAccessTokenIssuer, JwtAccessTokenIssuer>();
        services.AddSingleton<IAuthRateLimiter, RedisAuthRateLimiter>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<ILibraryRepository, LibraryRepository>();
        services.AddScoped<ITrackReadRepository, TrackReadRepository>();
        services.AddScoped<IPlaylistRepository, PlaylistRepository>();
        services.AddScoped<ITrackSearchRepository, TrackSearchRepository>();
        services.AddScoped<ITrackStreamRepository, TrackStreamRepository>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName));

        return services;
    }
}
