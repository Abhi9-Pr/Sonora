using MediatR;
using Sonora.Application.Common;

namespace Sonora.Application.Streaming;

public sealed record ResolveStreamQuery(Guid TrackId, bool AdFreeOnly) : IRequest<Result<PlaybackHandle>>;
