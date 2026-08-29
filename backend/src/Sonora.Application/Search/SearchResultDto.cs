namespace Sonora.Application.Search;

public sealed record SearchSourceDto(string Key, bool AdFree, int? Bitrate, double Confidence);

public sealed record SearchTrackDto(
    Guid TrackId,
    string Title,
    IReadOnlyList<string> Artists,
    int? DurationMs,
    string? ArtworkUrl,
    IReadOnlyList<SearchSourceDto> Sources,
    string BestSource);

public sealed record SearchResultDto(
    IReadOnlyList<SearchTrackDto> Results,
    IReadOnlyList<string> DegradedSources);
