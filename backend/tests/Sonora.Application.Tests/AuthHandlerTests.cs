using Sonora.Application.Auth;
using Sonora.Application.Common.Exceptions;
using Sonora.Domain.Entities;
using Xunit;

namespace Sonora.Application.Tests;

public sealed class AuthHandlerTests
{
    [Fact]
    public async Task Register_issues_tokens_for_new_user()
    {
        var fixture = new Fixture();

        var result = await fixture.Register.Handle(
            new RegisterUserCommand("Ada@Example.com", "password1", "Ada"),
            CancellationToken.None);

        var user = Assert.Single(fixture.Auth.Users);
        Assert.Equal("ada@example.com", user.Email);
        Assert.Equal("hashed:password1", user.PasswordHash);
        Assert.Equal("Ada", user.DisplayName);
        Assert.Equal($"access:{user.Id}", result.AccessToken);
        Assert.Equal("tok-1", result.RefreshToken);
        Assert.Equal(900, result.ExpiresIn);
        Assert.Equal("Bearer", result.TokenType);
        Assert.Single(fixture.Auth.Tokens);
    }

    [Fact]
    public async Task Register_rejects_duplicate_email()
    {
        var fixture = new Fixture();
        await fixture.Register.Handle(
            new RegisterUserCommand("ada@example.com", "password1", "Ada"),
            CancellationToken.None);

        await Assert.ThrowsAsync<ConflictException>(() =>
            fixture.Register.Handle(
                new RegisterUserCommand("ADA@example.com", "password1", "Ada"),
                CancellationToken.None));
    }

    [Fact]
    public async Task Login_returns_tokens_for_valid_credentials()
    {
        var fixture = new Fixture();
        await fixture.Register.Handle(
            new RegisterUserCommand("ada@example.com", "password1", "Ada"),
            CancellationToken.None);

        var result = await fixture.Login.Handle(
            new LoginCommand("ada@example.com", "password1"),
            CancellationToken.None);

        Assert.Equal("tok-2", result.RefreshToken);
        Assert.Equal(2, fixture.Auth.Tokens.Count);
    }

    [Fact]
    public async Task Login_rejects_invalid_password()
    {
        var fixture = new Fixture();
        await fixture.Register.Handle(
            new RegisterUserCommand("ada@example.com", "password1", "Ada"),
            CancellationToken.None);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            fixture.Login.Handle(new LoginCommand("ada@example.com", "wrong-pass"), CancellationToken.None));
    }

    [Fact]
    public async Task Refresh_rotates_token_and_revokes_previous()
    {
        var fixture = new Fixture();
        var registered = await fixture.Register.Handle(
            new RegisterUserCommand("ada@example.com", "password1", "Ada"),
            CancellationToken.None);

        var refreshed = await fixture.Refresh.Handle(
            new RefreshTokenCommand(registered.RefreshToken),
            CancellationToken.None);

        Assert.Equal("tok-2", refreshed.RefreshToken);
        Assert.True(fixture.Auth.Tokens[0].IsRevoked);
        Assert.Equal(fixture.Auth.Tokens[1].Id, fixture.Auth.Tokens[0].ReplacedByTokenId);
        Assert.False(fixture.Auth.Tokens[1].IsRevoked);
    }

    [Fact]
    public async Task Refresh_reuse_of_revoked_token_revokes_family()
    {
        var fixture = new Fixture();
        var registered = await fixture.Register.Handle(
            new RegisterUserCommand("ada@example.com", "password1", "Ada"),
            CancellationToken.None);

        var rotated = await fixture.Refresh.Handle(
            new RefreshTokenCommand(registered.RefreshToken),
            CancellationToken.None);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            fixture.Refresh.Handle(new RefreshTokenCommand(registered.RefreshToken), CancellationToken.None));

        Assert.All(fixture.Auth.Tokens, token => Assert.True(token.IsRevoked));

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            fixture.Refresh.Handle(new RefreshTokenCommand(rotated.RefreshToken), CancellationToken.None));
    }

    private sealed class Fixture
    {
        public Fixture()
        {
            Auth = new InMemoryAuthRepository();
            var passwords = new FakePasswordHasher();
            var access = new FakeAccessTokens();
            var refresh = new FakeRefreshTokens();
            var rates = new AllowAllRateLimiter();
            var time = TimeProvider.System;
            Register = new RegisterUserHandler(Auth, passwords, access, refresh, rates, time);
            Login = new LoginHandler(Auth, passwords, access, refresh, rates, time);
            Refresh = new RefreshTokenHandler(Auth, access, refresh, time);
        }

        public InMemoryAuthRepository Auth { get; }
        public RegisterUserHandler Register { get; }
        public LoginHandler Login { get; }
        public RefreshTokenHandler Refresh { get; }
    }

    private sealed class InMemoryAuthRepository : IAuthRepository
    {
        public List<User> Users { get; } = [];
        public List<RefreshToken> Tokens { get; } = [];

        public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken) =>
            Task.FromResult(Users.Any(user => user.Email == email));

        public Task AddUserAsync(User user, CancellationToken cancellationToken)
        {
            Users.Add(user);
            return Task.CompletedTask;
        }

        public Task<User?> FindUserByEmailAsync(string email, CancellationToken cancellationToken) =>
            Task.FromResult(Users.FirstOrDefault(user => user.Email == email));

        public Task<User?> FindUserByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Users.FirstOrDefault(user => user.Id == id));

        public Task AddRefreshTokenAsync(RefreshToken token, CancellationToken cancellationToken)
        {
            Tokens.Add(token);
            return Task.CompletedTask;
        }

        public Task<RefreshToken?> FindRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken) =>
            Task.FromResult(Tokens.FirstOrDefault(token => token.TokenHash == tokenHash));

        public Task<IReadOnlyList<RefreshToken>> ListRefreshTokensForUserAsync(
            Guid userId,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<RefreshToken>>(Tokens.Where(token => token.UserId == userId).ToArray());

        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => $"hashed:{password}";

        public bool Verify(string password, string passwordHash) => passwordHash == $"hashed:{password}";
    }

    private sealed class FakeAccessTokens : IAccessTokenIssuer
    {
        public TimeSpan Lifetime => AuthDefaults.AccessTokenLifetime;

        public string Create(User user) => $"access:{user.Id}";
    }

    private sealed class FakeRefreshTokens : IRefreshTokenService
    {
        private int _n;

        public (string Raw, string Hash) Issue()
        {
            _n++;
            return ($"tok-{_n}", $"hash-{_n}");
        }

        public string Hash(string rawToken) =>
            rawToken.StartsWith("tok-", StringComparison.Ordinal)
                ? "hash-" + rawToken["tok-".Length..]
                : $"hashed:{rawToken}";
    }

    private sealed class AllowAllRateLimiter : IAuthRateLimiter
    {
        public Task EnsureAllowedAsync(string email, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
