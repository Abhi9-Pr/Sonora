namespace Sonora.Application.Search;

public sealed record SourceCandidate(
    string SourceKey,
    string SourceTrackId,
    string Title,
    IReadOnlyList<string> ArtistNames,
    int? DurationMs,
    string? ArtworkUrl,
    string? Isrc,
    string? MbRecordingId,
    int? Bitrate,
    bool IsAdFree,
    bool OfflineAllowed,
    int? RawPopularity);
