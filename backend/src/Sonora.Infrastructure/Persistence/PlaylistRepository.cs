using Microsoft.EntityFrameworkCore;
using Sonora.Application.Playlists;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence;

public sealed class PlaylistRepository : IPlaylistRepository
{
    private readonly SonoraDbContext _db;

    public PlaylistRepository(SonoraDbContext db)
    {
        _db = db;
    }

    public Task<Playlist?> FindOwnedAsync(Guid userId, Guid playlistId, CancellationToken cancellationToken) =>
        _db.Playlists
            .Include(playlist => playlist.Items)
            .FirstOrDefaultAsync(playlist => playlist.Id == playlistId && playlist.UserId == userId, cancellationToken);

    public async Task<IReadOnlyList<Playlist>> ListOwnedAsync(Guid userId, CancellationToken cancellationToken)
    {
        var playlists = await _db.Playlists
            .AsNoTracking()
            .Where(playlist => playlist.UserId == userId)
            .OrderByDescending(playlist => playlist.UpdatedAt)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return playlists;
    }

    public async Task<IReadOnlyDictionary<Guid, int>> CountItemsAsync(
        IReadOnlyCollection<Guid> playlistIds,
        CancellationToken cancellationToken)
    {
        if (playlistIds.Count == 0)
        {
            return new Dictionary<Guid, int>();
        }

        return await _db.PlaylistItems
            .AsNoTracking()
            .Where(item => playlistIds.Contains(item.PlaylistId))
            .GroupBy(item => item.PlaylistId)
            .ToDictionaryAsync(group => group.Key, group => group.Count(), cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task AddAsync(Playlist playlist, CancellationToken cancellationToken)
    {
        await _db.Playlists.AddAsync(playlist, cancellationToken).ConfigureAwait(false);
    }

    public Task RemoveAsync(Playlist playlist, CancellationToken cancellationToken)
    {
        _db.Playlists.Remove(playlist);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _db.SaveChangesAsync(cancellationToken);

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await work(cancellationToken).ConfigureAwait(false);
            await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            throw;
        }
    }
}
