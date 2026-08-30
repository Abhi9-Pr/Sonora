using Sonora.Application.Common;
using Sonora.Domain.ValueObjects;

namespace Sonora.Application.Streaming;

public interface IStreamResolver
{
    Task<Result<PlaybackHandle>> ResolveAsync(
        Guid trackId,
        UserPreferences prefs,
        CancellationToken cancellationToken);
}
