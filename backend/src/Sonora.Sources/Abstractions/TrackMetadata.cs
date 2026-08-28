namespace Sonora.Sources.Abstractions;

public sealed record TrackMetadata(
    string SourceKey,
    string SourceTrackId,
    string Title,
    IReadOnlyList<string> ArtistNames,
    int? DurationMs,
    string? ArtworkUrl,
    string? Isrc,
    string? AlbumName,
    int? ReleaseYear,
    bool OfflineAllowed);
