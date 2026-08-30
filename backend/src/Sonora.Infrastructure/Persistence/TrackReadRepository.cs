using Microsoft.EntityFrameworkCore;
using Sonora.Application.Library;
using Sonora.Application.Search;
using Sonora.Domain.Enums;

namespace Sonora.Infrastructure.Persistence;

public sealed class TrackReadRepository : ITrackReadRepository
{
    private readonly SonoraDbContext _db;

    public TrackReadRepository(SonoraDbContext db)
    {
        _db = db;
    }

    public Task<bool> ExistsAsync(Guid trackId, CancellationToken cancellationToken) =>
        _db.Tracks.AnyAsync(track => track.Id == trackId, cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, SearchTrackDto>> GetDtosAsync(
        IReadOnlyCollection<Guid> trackIds,
        CancellationToken cancellationToken)
    {
        if (trackIds.Count == 0)
        {
            return new Dictionary<Guid, SearchTrackDto>();
        }

        var tracks = await _db.Tracks
            .AsNoTracking()
            .Include(track => track.SourceLinks)
            .Include(track => track.TrackArtists)
            .Where(track => trackIds.Contains(track.Id))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var artistIds = tracks.SelectMany(track => track.TrackArtists.Select(link => link.ArtistId)).Distinct().ToArray();
        var names = await _db.Artists
            .AsNoTracking()
            .Where(artist => artistIds.Contains(artist.Id))
            .ToDictionaryAsync(artist => artist.Id, artist => artist.Name, cancellationToken)
            .ConfigureAwait(false);

        return tracks.ToDictionary(track => track.Id, track => Map(track, names));
    }

    private static SearchTrackDto Map(Domain.Entities.Track track, IReadOnlyDictionary<Guid, string> artistNames)
    {
        var artists = track.TrackArtists
            .OrderBy(link => link.Role == ArtistRole.Primary ? 0 : 1)
            .ThenBy(link => artistNames.GetValueOrDefault(link.ArtistId))
            .Select(link => artistNames.GetValueOrDefault(link.ArtistId))
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Cast<string>()
            .ToArray();

        var sources = track.SourceLinks
            .Select(link => new SearchSourceDto(link.SourceKey, link.IsAdFree, link.Bitrate, link.MatchConfidence))
            .ToArray();

        var bestSource = sources
            .OrderByDescending(source => source.Confidence)
            .ThenBy(source => source.Key, StringComparer.OrdinalIgnoreCase)
            .Select(source => source.Key)
            .FirstOrDefault() ?? string.Empty;

        return new SearchTrackDto(
            track.Id,
            track.Title,
            artists,
            track.DurationMs,
            track.ArtworkUrl,
            sources,
            bestSource);
    }
}
