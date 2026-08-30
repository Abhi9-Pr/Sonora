using MediatR;

namespace Sonora.Application.Playlists;

public sealed record ListPlaylistsQuery : IRequest<IReadOnlyList<PlaylistSummaryDto>>;

public sealed record GetPlaylistQuery(Guid PlaylistId) : IRequest<PlaylistDetailDto>;

public sealed record CreatePlaylistCommand(string Name, string? Description) : IRequest<PlaylistDetailDto>;

public sealed record PatchPlaylistCommand(Guid PlaylistId, string? Name, string? Description)
    : IRequest<PlaylistDetailDto>;

public sealed record DeletePlaylistCommand(Guid PlaylistId) : IRequest<Unit>;

public sealed record AddPlaylistItemsCommand(Guid PlaylistId, IReadOnlyList<Guid> TrackIds, int? Position)
    : IRequest<PlaylistDetailDto>;

public sealed record RemovePlaylistItemsCommand(Guid PlaylistId, IReadOnlyList<Guid> TrackIds) : IRequest<Unit>;

public sealed record ReorderPlaylistItemsCommand(Guid PlaylistId, int From, int To) : IRequest<PlaylistDetailDto>;
