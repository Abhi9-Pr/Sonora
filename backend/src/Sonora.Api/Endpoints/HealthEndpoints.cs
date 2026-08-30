using System.Net.Sockets;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Sonora.Infrastructure.Persistence;

namespace Sonora.Api.Endpoints;

public sealed class HealthEndpoints : IEndpointGroup
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/health", GetHealthAsync).AllowAnonymous();
    }

    void IEndpointGroup.Map(RouteGroupBuilder group) => Map(group);

    private static async Task<IResult> GetHealthAsync(
        SonoraDbContext db,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var dbUp = await IsDatabaseUpAsync(db, cancellationToken).ConfigureAwait(false);
        var redisUp = await IsRedisUpAsync(configuration, cancellationToken).ConfigureAwait(false);
        var healthy = dbUp && redisUp;

        var payload = new
        {
            status = healthy ? "healthy" : "unhealthy",
            db = dbUp ? "up" : "down",
            redis = redisUp ? "up" : "down"
        };

        return healthy ? Results.Ok(payload) : Results.Json(payload, statusCode: StatusCodes.Status503ServiceUnavailable);
    }

    private static async Task<bool> IsDatabaseUpAsync(SonoraDbContext db, CancellationToken cancellationToken)
    {
        try
        {
            return await db.Database.CanConnectAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static async Task<bool> IsRedisUpAsync(IConfiguration configuration, CancellationToken cancellationToken)
    {
        try
        {
            var (host, port) = ParseRedisEndpoint(configuration.GetConnectionString("Redis"));
            using var client = new TcpClient();
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(2));
            await client.ConnectAsync(host, port, cts.Token).ConfigureAwait(false);
            return client.Connected;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static (string Host, int Port) ParseRedisEndpoint(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return ("127.0.0.1", 6379);
        }

        var endpoint = connectionString.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)[0];
        var parts = endpoint.Split(':', StringSplitOptions.TrimEntries);
        if (parts.Length == 2 && int.TryParse(parts[1], out var port))
        {
            return (parts[0], port);
        }

        return (endpoint, 6379);
    }
}
