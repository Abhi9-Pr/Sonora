using Sonora.Application.Streaming;

namespace Sonora.Sources.Abstractions;

public interface IMusicSource
{
    string Key { get; }
    int Priority { get; }
    bool IsAdFree { get; }
    bool SupportsOffline { get; }
    SourceCapabilities Caps { get; }

    Task<IReadOnlyList<TrackCandidate>> SearchAsync(SearchQuery query, CancellationToken cancellationToken);

    Task<PlaybackHandle> ResolveStreamAsync(string sourceTrackId, CancellationToken cancellationToken);

    Task<TrackMetadata> GetMetadataAsync(string sourceTrackId, CancellationToken cancellationToken);
}
