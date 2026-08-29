using Microsoft.EntityFrameworkCore;
using Sonora.Application.Search;
using Sonora.Domain;
using Sonora.Domain.Entities;
using Sonora.Domain.Enums;
using Sonora.Infrastructure.Persistence;

namespace Sonora.Infrastructure.Persistence;

public sealed class TrackSearchRepository : ITrackSearchRepository
{
    private readonly SonoraDbContext _db;

    public TrackSearchRepository(SonoraDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> UpsertAsync(
        IReadOnlyList<SourceCandidate> cluster,
        IReadOnlyDictionary<string, double> confidenceBySourceKey,
        CancellationToken cancellationToken)
    {
        var primary = cluster
            .OrderByDescending(candidate => !string.IsNullOrWhiteSpace(candidate.Isrc))
            .ThenByDescending(candidate => candidate.RawPopularity ?? 0)
            .First();

        var track = await FindExistingAsync(cluster, primary, cancellationToken).ConfigureAwait(false);
        if (track is null)
        {
            track = Track.Create(
                primary.Title,
                primary.MbRecordingId,
                primary.Isrc,
                primary.DurationMs,
                primary.ArtworkUrl);
            _db.Tracks.Add(track);
        }

        foreach (var candidate in cluster.GroupBy(item => item.SourceKey, StringComparer.OrdinalIgnoreCase).Select(group => group.First()))
        {
            if (track.SourceLinks.Any(link => string.Equals(link.SourceKey, candidate.SourceKey, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            var confidence = confidenceBySourceKey.GetValueOrDefault(candidate.SourceKey, 0d);
            track.AddSourceLink(
                candidate.SourceKey,
                candidate.SourceTrackId,
                candidate.IsAdFree,
                candidate.OfflineAllowed,
                Math.Clamp(confidence, 0d, 1d),
                candidate.Bitrate,
                DateTimeOffset.UtcNow);
        }

        foreach (var name in cluster.SelectMany(candidate => candidate.ArtistNames).Where(value => !string.IsNullOrWhiteSpace(value)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var nameNorm = TextNormalizer.Normalize(name);
            var artist = await _db.Artists.FirstOrDefaultAsync(
                    item => item.NameNorm == nameNorm,
                    cancellationToken)
                .ConfigureAwait(false);
            artist ??= CreateArtist(name);

            if (track.TrackArtists.Any(link => link.ArtistId == artist.Id))
            {
                continue;
            }

            track.AddArtist(artist.Id, ArtistRole.Primary);
        }

        await _db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return track.Id;
    }

    private async Task<Track?> FindExistingAsync(
        IReadOnlyList<SourceCandidate> cluster,
        SourceCandidate primary,
        CancellationToken cancellationToken)
    {
        var isrc = cluster.Select(candidate => candidate.Isrc)
            .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))
            ?.Trim()
            .ToUpperInvariant();
        if (isrc is not null)
        {
            var byIsrc = await _db.Tracks
                .Include(track => track.SourceLinks)
                .Include(track => track.TrackArtists)
                .FirstOrDefaultAsync(track => track.Isrc == isrc, cancellationToken)
                .ConfigureAwait(false);
            if (byIsrc is not null)
            {
                return byIsrc;
            }
        }

        var mbid = cluster.Select(candidate => candidate.MbRecordingId)
            .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
        if (mbid is not null)
        {
            var byMbid = await _db.Tracks
                .Include(track => track.SourceLinks)
                .Include(track => track.TrackArtists)
                .FirstOrDefaultAsync(track => track.MbRecordingId == mbid, cancellationToken)
                .ConfigureAwait(false);
            if (byMbid is not null)
            {
                return byMbid;
            }
        }

        if (primary.DurationMs is not int duration)
        {
            return null;
        }

        var titleNorm = TextNormalizer.Normalize(primary.Title);
        var min = duration - TrackMatcher.DurationToleranceMs;
        var max = duration + TrackMatcher.DurationToleranceMs;
        return await _db.Tracks
            .Include(track => track.SourceLinks)
            .Include(track => track.TrackArtists)
            .FirstOrDefaultAsync(
                track => track.TitleNorm == titleNorm
                         && track.DurationMs != null
                         && track.DurationMs >= min
                         && track.DurationMs <= max,
                cancellationToken)
            .ConfigureAwait(false);
    }

    private Artist CreateArtist(string name)
    {
        var artist = Artist.Create(name);
        _db.Artists.Add(artist);
        return artist;
    }
}
