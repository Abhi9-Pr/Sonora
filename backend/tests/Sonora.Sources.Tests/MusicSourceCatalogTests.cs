using Sonora.Application.Streaming;
using Sonora.Sources.Abstractions;
using Sonora.Sources.Catalog;
using Sonora.Sources.Registry;
using Xunit;

namespace Sonora.Sources.Tests;

public sealed class MusicSourceCatalogTests
{
    [Fact]
    public void GetAll_stream_sources_skips_search_only_adapters()
    {
        var stream = new FakeSource("audius", 10, adFree: true, SourceCapabilities.Stream);
        var searchOnly = new FakeSource("searchy", 1, adFree: true, SourceCapabilities.Search);
        var catalog = new MusicSourceCatalog(new MusicSourceRegistry([searchOnly, stream]));

        var sources = catalog.GetAll();

        var mapped = Assert.Single(sources);
        Assert.Equal("audius", mapped.Key);
        Assert.True(mapped.IsAdFree);
        Assert.Equal(10, mapped.Priority);
    }

    [Fact]
    public async Task Stream_adapter_forwards_resolve_to_IMusicSource()
    {
        var handle = new PlaybackHandle.DirectStream(new Uri("https://cdn.example/a.mp3"), "audio/mpeg", null, null);
        var source = new FakeSource("audius", 10, adFree: true, SourceCapabilities.Stream, handle);
        var catalog = new MusicSourceCatalog(new MusicSourceRegistry([source]));

        var resolved = await catalog.GetAll()[0].ResolveStreamAsync("track-1", CancellationToken.None);

        Assert.Same(handle, resolved);
        Assert.Equal("track-1", source.LastSourceTrackId);
    }

    private sealed class FakeSource : IMusicSource
    {
        private readonly PlaybackHandle? _handle;

        public FakeSource(string key, int priority, bool adFree, SourceCapabilities caps, PlaybackHandle? handle = null)
        {
            Key = key;
            Priority = priority;
            IsAdFree = adFree;
            Caps = caps;
            _handle = handle;
        }

        public string Key { get; }
        public int Priority { get; }
        public bool IsAdFree { get; }
        public bool SupportsOffline => false;
        public SourceCapabilities Caps { get; }
        public string? LastSourceTrackId { get; private set; }

        public Task<IReadOnlyList<TrackCandidate>> SearchAsync(SearchQuery query, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<TrackMetadata> GetMetadataAsync(string sourceTrackId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<PlaybackHandle> ResolveStreamAsync(string sourceTrackId, CancellationToken cancellationToken)
        {
            LastSourceTrackId = sourceTrackId;
            return Task.FromResult(_handle ?? new PlaybackHandle.LocalFile("x"));
        }
    }
}
