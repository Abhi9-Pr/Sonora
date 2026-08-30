using Sonora.Application.Search;
using Sonora.Application.Streaming;
using Sonora.Sources.Abstractions;

namespace Sonora.Sources.Catalog;

public sealed class MusicSourceCatalog : IMusicSourceCatalog, IStreamSourceCatalog
{
    private readonly IMusicSourceRegistry _registry;

    public MusicSourceCatalog(IMusicSourceRegistry registry)
    {
        _registry = registry;
    }

    public IReadOnlyList<IStreamSource> GetAll() =>
        _registry.GetAll()
            .Where(source => source.Caps.HasFlag(SourceCapabilities.Stream))
            .Select(source => (IStreamSource)new StreamSourceAdapter(source))
            .ToArray();

    public IReadOnlyList<ISearchableSource> GetEnabled(bool adFreeOnly, IReadOnlyList<string>? sourceKeys)
    {
        var enabled = _registry.GetEnabled(adFreeOnly)
            .Where(source => source.Caps.HasFlag(SourceCapabilities.Search));

        if (sourceKeys is { Count: > 0 })
        {
            var allowed = sourceKeys.ToHashSet(StringComparer.OrdinalIgnoreCase);
            enabled = enabled.Where(source => allowed.Contains(source.Key));
        }

        return enabled.Select(source => (ISearchableSource)new SearchableSourceAdapter(source)).ToArray();
    }

    private sealed class SearchableSourceAdapter : ISearchableSource
    {
        private readonly IMusicSource _source;

        public SearchableSourceAdapter(IMusicSource source)
        {
            _source = source;
        }

        public string Key => _source.Key;
        public int Priority => _source.Priority;

        public async Task<IReadOnlyList<SourceCandidate>> SearchAsync(
            string text,
            IReadOnlyList<string> types,
            int limit,
            CancellationToken cancellationToken)
        {
            var hits = await _source.SearchAsync(new SearchQuery(text, types, limit, Market: null), cancellationToken)
                .ConfigureAwait(false);
            return hits.Select(hit => new SourceCandidate(
                    hit.SourceKey,
                    hit.SourceTrackId,
                    hit.Title,
                    hit.ArtistNames,
                    hit.DurationMs,
                    hit.ArtworkUrl,
                    hit.Isrc,
                    MbRecordingId: null,
                    hit.Bitrate,
                    hit.IsAdFree,
                    _source.SupportsOffline,
                    hit.RawPopularity))
                .ToArray();
        }
    }

    private sealed class StreamSourceAdapter : IStreamSource
    {
        private readonly IMusicSource _source;

        public StreamSourceAdapter(IMusicSource source)
        {
            _source = source;
        }

        public string Key => _source.Key;
        public int Priority => _source.Priority;
        public bool IsAdFree => _source.IsAdFree;

        public Task<PlaybackHandle> ResolveStreamAsync(string sourceTrackId, CancellationToken cancellationToken) =>
            _source.ResolveStreamAsync(sourceTrackId, cancellationToken);
    }
}
