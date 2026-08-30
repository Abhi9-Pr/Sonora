using MediatR;

namespace Sonora.Application.Library;

public sealed record ListLibraryTracksQuery(string? Cursor, int Limit = 50) : IRequest<LibraryPageDto>;

public sealed record LikeTrackCommand(Guid TrackId) : IRequest<Unit>;

public sealed record UnlikeTrackCommand(Guid TrackId) : IRequest<Unit>;
