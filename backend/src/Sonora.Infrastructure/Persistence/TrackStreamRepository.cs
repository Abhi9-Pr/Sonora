using Microsoft.EntityFrameworkCore;
using Sonora.Application.Streaming;

namespace Sonora.Infrastructure.Persistence;

public sealed class TrackStreamRepository : ITrackStreamRepository
{
    private readonly SonoraDbContext _db;

    public TrackStreamRepository(SonoraDbContext db)
    {
        _db = db;
    }

    public async Task<TrackStreamRecord?> FindAsync(Guid trackId, CancellationToken cancellationToken)
    {
        var track = await _db.Tracks
            .AsNoTracking()
            .Include(entity => entity.SourceLinks)
            .FirstOrDefaultAsync(entity => entity.Id == trackId, cancellationToken)
            .ConfigureAwait(false);

        if (track is null)
        {
            return null;
        }

        var bindings = track.SourceLinks
            .Select(link => new TrackSourceBinding(link.SourceKey, link.SourceTrackId, link.IsAdFree))
            .ToArray();
        return new TrackStreamRecord(track.Id, bindings);
    }
}
