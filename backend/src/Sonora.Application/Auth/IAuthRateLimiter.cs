namespace Sonora.Application.Auth;

public interface IAuthRateLimiter
{
    Task EnsureAllowedAsync(string email, CancellationToken cancellationToken);
}
