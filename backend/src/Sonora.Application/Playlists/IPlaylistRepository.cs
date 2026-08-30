using MediatR;
using Sonora.Domain.Entities;

namespace Sonora.Application.Playlists;

public interface IPlaylistRepository
{
    Task<Playlist?> FindOwnedAsync(Guid userId, Guid playlistId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Playlist>> ListOwnedAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, int>> CountItemsAsync(
        IReadOnlyCollection<Guid> playlistIds,
        CancellationToken cancellationToken);

    Task AddAsync(Playlist playlist, CancellationToken cancellationToken);

    Task RemoveAsync(Playlist playlist, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken);
}
