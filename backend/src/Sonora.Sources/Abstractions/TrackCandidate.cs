namespace Sonora.Sources.Abstractions;

public sealed record TrackCandidate(
    string SourceKey,
    string SourceTrackId,
    string Title,
    IReadOnlyList<string> ArtistNames,
    int? DurationMs,
    string? ArtworkUrl,
    string? Isrc,
    int? Bitrate,
    bool IsAdFree,
    int? RawPopularity);
