using Sonora.Sources.Abstractions;

namespace Sonora.Sources.Audius;

internal static class AudiusTrackMapper
{
    public const string SourceKey = "audius";

    public static TrackCandidate ToCandidate(AudiusTrackDto track) =>
        new(
            SourceKey,
            track.Id ?? string.Empty,
            track.Title ?? string.Empty,
            ArtistNames(track),
            DurationMs(track.Duration),
            ArtworkUrl(track.Artwork),
            NormalizeOptional(track.Isrc),
            Bitrate(track.Bitrate),
            IsAdFree: true,
            track.PlayCount);

    public static TrackMetadata ToMetadata(AudiusTrackDto track) =>
        new(
            SourceKey,
            track.Id ?? string.Empty,
            track.Title ?? string.Empty,
            ArtistNames(track),
            DurationMs(track.Duration),
            ArtworkUrl(track.Artwork),
            NormalizeOptional(track.Isrc),
            NormalizeOptional(track.AlbumBacklink?.PlaylistName),
            ReleaseYear(track.ReleaseDate),
            track.Downloadable == true);

    private static IReadOnlyList<string> ArtistNames(AudiusTrackDto track)
    {
        var name = track.User?.Name ?? track.User?.Handle;
        return string.IsNullOrWhiteSpace(name) ? [] : [name];
    }

    private static int? DurationMs(int? durationSeconds) =>
        durationSeconds is > 0 ? durationSeconds.Value * 1000 : null;

    private static string? ArtworkUrl(AudiusArtworkDto? artwork) =>
        NormalizeOptional(artwork?.Size1000 ?? artwork?.Size480 ?? artwork?.Size150);

    private static int? Bitrate(int? bitrate) => bitrate is > 0 ? bitrate : null;

    private static int? ReleaseYear(string? releaseDate)
    {
        if (string.IsNullOrWhiteSpace(releaseDate))
        {
            return null;
        }

        return DateTimeOffset.TryParse(releaseDate, out var parsed) ? parsed.Year : null;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
