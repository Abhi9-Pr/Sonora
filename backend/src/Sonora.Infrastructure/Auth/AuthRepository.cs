using Microsoft.EntityFrameworkCore;
using Sonora.Application.Auth;
using Sonora.Domain.Entities;
using Sonora.Infrastructure.Persistence;

namespace Sonora.Infrastructure.Auth;

public sealed class AuthRepository : IAuthRepository
{
    private readonly SonoraDbContext _db;

    public AuthRepository(SonoraDbContext db)
    {
        _db = db;
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken) =>
        _db.Users.AnyAsync(user => user.Email == email, cancellationToken);

    public async Task AddUserAsync(User user, CancellationToken cancellationToken)
    {
        await _db.Users.AddAsync(user, cancellationToken).ConfigureAwait(false);
    }

    public Task<User?> FindUserByEmailAsync(string email, CancellationToken cancellationToken) =>
        _db.Users.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);

    public Task<User?> FindUserByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _db.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public async Task AddRefreshTokenAsync(RefreshToken token, CancellationToken cancellationToken)
    {
        await _db.RefreshTokens.AddAsync(token, cancellationToken).ConfigureAwait(false);
    }

    public Task<RefreshToken?> FindRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        _db.RefreshTokens.FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

    public async Task<IReadOnlyList<RefreshToken>> ListRefreshTokensForUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await _db.RefreshTokens
            .Where(token => token.UserId == userId)
            .ToArrayAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _db.SaveChangesAsync(cancellationToken);
}
