using Microsoft.EntityFrameworkCore;
using Sonora.Application.Library;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence;

public sealed class LibraryRepository : ILibraryRepository
{
    private readonly SonoraDbContext _db;

    public LibraryRepository(SonoraDbContext db)
    {
        _db = db;
    }

    public Task<LibraryTrack?> FindAsync(Guid userId, Guid trackId, CancellationToken cancellationToken) =>
        _db.LibraryTracks.FirstOrDefaultAsync(
            item => item.UserId == userId && item.TrackId == trackId,
            cancellationToken);

    public async Task AddAsync(LibraryTrack item, CancellationToken cancellationToken)
    {
        await _db.LibraryTracks.AddAsync(item, cancellationToken).ConfigureAwait(false);
    }

    public Task RemoveAsync(LibraryTrack item, CancellationToken cancellationToken)
    {
        _db.LibraryTracks.Remove(item);
        return Task.CompletedTask;
    }

    public async Task<(IReadOnlyList<LibraryTrack> Items, bool HasMore)> ListAsync(
        Guid userId,
        DateTimeOffset? cursorAddedAt,
        Guid? cursorId,
        int limit,
        CancellationToken cancellationToken)
    {
        var query = _db.LibraryTracks.AsNoTracking().Where(item => item.UserId == userId);
        if (cursorAddedAt is { } addedAt && cursorId is { } id)
        {
            query = query.Where(item =>
                item.AddedAt < addedAt || (item.AddedAt == addedAt && string.CompareOrdinal(item.Id.ToString(), id.ToString()) < 0));
        }

        var page = await query
            .OrderByDescending(item => item.AddedAt)
            .ThenByDescending(item => item.Id)
            .Take(limit + 1)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var hasMore = page.Count > limit;
        if (hasMore)
        {
            page.RemoveAt(page.Count - 1);
        }

        return (page, hasMore);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _db.SaveChangesAsync(cancellationToken);
}
