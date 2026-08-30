using Sonora.Application.Auth;
using Sonora.Application.Common.Caching;
using Sonora.Application.Common.Exceptions;

namespace Sonora.Infrastructure.Auth;

public sealed class RedisAuthRateLimiter : IAuthRateLimiter
{
    private const double Capacity = AuthDefaults.RateLimitAttempts;

    private readonly ICacheService _cache;

    public RedisAuthRateLimiter(ICacheService cache)
    {
        _cache = cache;
    }

    public async Task EnsureAllowedAsync(string email, CancellationToken cancellationToken)
    {
        var key = $"auth:ratelimit:{email.Trim().ToLowerInvariant()}";
        var now = DateTimeOffset.UtcNow;
        var bucket = await _cache.GetAsync<Bucket>(key, cancellationToken).ConfigureAwait(false)
                     ?? new Bucket(Capacity, now.ToUnixTimeMilliseconds());

        var elapsedMs = Math.Max(0, now.ToUnixTimeMilliseconds() - bucket.LastRefillUnixMs);
        var refillPerMs = Capacity / AuthDefaults.RateLimitWindow.TotalMilliseconds;
        var tokens = Math.Min(Capacity, bucket.Tokens + (elapsedMs * refillPerMs));
        if (tokens < 1)
        {
            var waitMs = (int)Math.Ceiling((1 - tokens) / refillPerMs);
            throw new RateLimitedException(Math.Max(1, waitMs / 1000), "Too many authentication attempts.");
        }

        tokens -= 1;
        await _cache
            .SetAsync(key, new Bucket(tokens, now.ToUnixTimeMilliseconds()), AuthDefaults.RateLimitWindow, cancellationToken)
            .ConfigureAwait(false);
    }

    public sealed record Bucket(double Tokens, long LastRefillUnixMs);
}
