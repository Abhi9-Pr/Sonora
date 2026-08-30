using MediatR;
using Sonora.Application.Common;
using Sonora.Domain.ValueObjects;

namespace Sonora.Application.Streaming;

public sealed class ResolveStreamHandler : IRequestHandler<ResolveStreamQuery, Result<PlaybackHandle>>
{
    private readonly IStreamResolver _resolver;

    public ResolveStreamHandler(IStreamResolver resolver)
    {
        _resolver = resolver;
    }

    public Task<Result<PlaybackHandle>> Handle(ResolveStreamQuery request, CancellationToken cancellationToken)
    {
        var prefs = UserPreferences.Create(adFreeOnly: request.AdFreeOnly);
        return _resolver.ResolveAsync(request.TrackId, prefs, cancellationToken);
    }
}
