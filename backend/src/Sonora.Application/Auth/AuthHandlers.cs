using MediatR;
using Sonora.Application.Common.Exceptions;
using Sonora.Domain.Entities;

namespace Sonora.Application.Auth;

public sealed class RegisterUserHandler : IRequestHandler<RegisterUserCommand, AuthResultDto>
{
    private readonly IAuthRepository _auth;
    private readonly IPasswordHasher _passwords;
    private readonly IAccessTokenIssuer _accessTokens;
    private readonly IRefreshTokenService _refreshTokens;
    private readonly IAuthRateLimiter _rateLimiter;
    private readonly TimeProvider _time;

    public RegisterUserHandler(
        IAuthRepository auth,
        IPasswordHasher passwords,
        IAccessTokenIssuer accessTokens,
        IRefreshTokenService refreshTokens,
        IAuthRateLimiter rateLimiter,
        TimeProvider time)
    {
        _auth = auth;
        _passwords = passwords;
        _accessTokens = accessTokens;
        _refreshTokens = refreshTokens;
        _rateLimiter = rateLimiter;
        _time = time;
    }

    public async Task<AuthResultDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        await _rateLimiter.EnsureAllowedAsync(email, cancellationToken).ConfigureAwait(false);

        if (await _auth.EmailExistsAsync(email, cancellationToken).ConfigureAwait(false))
        {
            throw new ConflictException("Email is already registered.");
        }

        var user = User.Create(email, _passwords.Hash(request.Password), request.DisplayName);
        await _auth.AddUserAsync(user, cancellationToken).ConfigureAwait(false);
        return await AuthTokenIssuer.IssueAsync(
                user,
                _auth,
                _accessTokens,
                _refreshTokens,
                _time,
                cancellationToken)
            .ConfigureAwait(false);
    }
}

public sealed class LoginHandler : IRequestHandler<LoginCommand, AuthResultDto>
{
    private readonly IAuthRepository _auth;
    private readonly IPasswordHasher _passwords;
    private readonly IAccessTokenIssuer _accessTokens;
    private readonly IRefreshTokenService _refreshTokens;
    private readonly IAuthRateLimiter _rateLimiter;
    private readonly TimeProvider _time;

    public LoginHandler(
        IAuthRepository auth,
        IPasswordHasher passwords,
        IAccessTokenIssuer accessTokens,
        IRefreshTokenService refreshTokens,
        IAuthRateLimiter rateLimiter,
        TimeProvider time)
    {
        _auth = auth;
        _passwords = passwords;
        _accessTokens = accessTokens;
        _refreshTokens = refreshTokens;
        _rateLimiter = rateLimiter;
        _time = time;
    }

    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        await _rateLimiter.EnsureAllowedAsync(email, cancellationToken).ConfigureAwait(false);

        var user = await _auth.FindUserByEmailAsync(email, cancellationToken).ConfigureAwait(false);
        if (user is null || !_passwords.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        return await AuthTokenIssuer.IssueAsync(
                user,
                _auth,
                _accessTokens,
                _refreshTokens,
                _time,
                cancellationToken)
            .ConfigureAwait(false);
    }
}

public sealed class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, AuthResultDto>
{
    private readonly IAuthRepository _auth;
    private readonly IAccessTokenIssuer _accessTokens;
    private readonly IRefreshTokenService _refreshTokens;
    private readonly TimeProvider _time;

    public RefreshTokenHandler(
        IAuthRepository auth,
        IAccessTokenIssuer accessTokens,
        IRefreshTokenService refreshTokens,
        TimeProvider time)
    {
        _auth = auth;
        _accessTokens = accessTokens;
        _refreshTokens = refreshTokens;
        _time = time;
    }

    public async Task<AuthResultDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var now = _time.GetUtcNow();
        var hash = _refreshTokens.Hash(request.RefreshToken);
        var existing = await _auth.FindRefreshTokenByHashAsync(hash, cancellationToken).ConfigureAwait(false);
        if (existing is null || existing.IsExpired(now))
        {
            throw new UnauthorizedException("Invalid refresh token.");
        }

        if (existing.IsRevoked)
        {
            await RevokeFamilyAsync(existing, now, cancellationToken).ConfigureAwait(false);
            await _auth.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw new UnauthorizedException("Refresh token reuse detected.");
        }

        var user = await _auth.FindUserByIdAsync(existing.UserId, cancellationToken).ConfigureAwait(false)
                   ?? throw new UnauthorizedException("Invalid refresh token.");

        var (raw, nextHash) = _refreshTokens.Issue();
        var replacement = RefreshToken.Create(user.Id, nextHash, now.Add(AuthDefaults.RefreshTokenLifetime));
        existing.Revoke(now, replacement.Id);
        await _auth.AddRefreshTokenAsync(replacement, cancellationToken).ConfigureAwait(false);
        await _auth.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return AuthTokenIssuer.ToResult(user, _accessTokens.Create(user), raw, _accessTokens.Lifetime);
    }

    private async Task RevokeFamilyAsync(RefreshToken seed, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var tokens = await _auth.ListRefreshTokensForUserAsync(seed.UserId, cancellationToken).ConfigureAwait(false);
        var byId = tokens.ToDictionary(token => token.Id);
        var current = seed;
        while (true)
        {
            var parent = tokens.FirstOrDefault(token => token.ReplacedByTokenId == current.Id);
            if (parent is null)
            {
                break;
            }

            current = parent;
        }

        var node = current;
        while (true)
        {
            node.Revoke(now);
            if (node.ReplacedByTokenId is not Guid nextId || !byId.TryGetValue(nextId, out var next))
            {
                break;
            }

            node = next;
        }
    }
}

public sealed class LogoutHandler : IRequestHandler<LogoutCommand, Unit>
{
    private readonly IAuthRepository _auth;
    private readonly IRefreshTokenService _refreshTokens;
    private readonly TimeProvider _time;

    public LogoutHandler(IAuthRepository auth, IRefreshTokenService refreshTokens, TimeProvider time)
    {
        _auth = auth;
        _refreshTokens = refreshTokens;
        _time = time;
    }

    public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var existing = await _auth
            .FindRefreshTokenByHashAsync(_refreshTokens.Hash(request.RefreshToken), cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null && !existing.IsRevoked)
        {
            existing.Revoke(_time.GetUtcNow());
            await _auth.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return Unit.Value;
    }
}

internal static class AuthTokenIssuer
{
    public static async Task<AuthResultDto> IssueAsync(
        User user,
        IAuthRepository auth,
        IAccessTokenIssuer accessTokens,
        IRefreshTokenService refreshTokens,
        TimeProvider time,
        CancellationToken cancellationToken)
    {
        var (raw, hash) = refreshTokens.Issue();
        var refresh = RefreshToken.Create(
            user.Id,
            hash,
            time.GetUtcNow().Add(AuthDefaults.RefreshTokenLifetime));
        await auth.AddRefreshTokenAsync(refresh, cancellationToken).ConfigureAwait(false);
        await auth.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ToResult(user, accessTokens.Create(user), raw, accessTokens.Lifetime);
    }

    public static AuthResultDto ToResult(User user, string accessToken, string refreshToken, TimeSpan lifetime) =>
        new(
            accessToken,
            refreshToken,
            (int)lifetime.TotalSeconds,
            "Bearer",
            new AuthUserDto(user.Id, user.Email, user.DisplayName));
}
