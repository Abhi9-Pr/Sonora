namespace Sonora.Application.Auth;

public static class AuthDefaults
{
    public static readonly TimeSpan AccessTokenLifetime = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(30);
    public const int RateLimitAttempts = 5;
    public static readonly TimeSpan RateLimitWindow = TimeSpan.FromMinutes(15);
}
