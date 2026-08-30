using Sonora.Application.Search;

namespace Sonora.Application.Playlists;

public sealed record PlaylistSummaryDto(
    Guid Id,
    string Name,
    string? Description,
    int ItemCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record PlaylistItemDto(
    Guid TrackId,
    int Position,
    DateTimeOffset AddedAt,
    SearchTrackDto? Track);

public sealed record PlaylistDetailDto(
    Guid Id,
    string Name,
    string? Description,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<PlaylistItemDto> Items);
