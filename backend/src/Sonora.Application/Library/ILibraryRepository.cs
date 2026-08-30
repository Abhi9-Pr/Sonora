using Sonora.Application.Search;
using Sonora.Domain.Entities;

namespace Sonora.Application.Library;

public interface ILibraryRepository
{
    Task<LibraryTrack?> FindAsync(Guid userId, Guid trackId, CancellationToken cancellationToken);

    Task AddAsync(LibraryTrack item, CancellationToken cancellationToken);

    Task RemoveAsync(LibraryTrack item, CancellationToken cancellationToken);

    Task<(IReadOnlyList<LibraryTrack> Items, bool HasMore)> ListAsync(
        Guid userId,
        DateTimeOffset? cursorAddedAt,
        Guid? cursorId,
        int limit,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public interface ITrackReadRepository
{
    Task<bool> ExistsAsync(Guid trackId, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<Guid, SearchTrackDto>> GetDtosAsync(
        IReadOnlyCollection<Guid> trackIds,
        CancellationToken cancellationToken);
}
