using Microsoft.Extensions.Logging.Abstractions;
using Sonora.Application.Common.Caching;
using Sonora.Application.Search;
using Xunit;

namespace Sonora.Application.Tests;

public sealed class SearchTracksHandlerTests
{
    [Fact]
    public async Task Handle_merges_hits_and_records_degraded_sources()
    {
        var healthy = new FakeSource("audius", 10, [NightRide("audius", "A1")]);
        var broken = new FakeSource("broken", 20, hits: null, throwOnSearch: true);
        var catalog = new FakeCatalog([healthy, broken]);
        var cache = new FakeCache();
        var tracks = new FakeTracks();
        var handler = new SearchTracksHandler(
            catalog,
            new TrackMatcher(),
            tracks,
            cache,
            NullLogger<SearchTracksHandler>.Instance);

        var result = await handler.Handle(
            new SearchTracksQuery("night", null, true, 25),
            CancellationToken.None);

        var track = Assert.Single(result.Results);
        Assert.Equal(tracks.LastId, track.TrackId);
        Assert.Equal("audius", track.BestSource);
        Assert.Equal(["broken"], result.DegradedSources);
        Assert.True(cache.Stored.ContainsKey("search:night:*:True:25"));
    }

    [Fact]
    public async Task Handle_returns_cached_result_without_calling_sources()
    {
        var cached = new SearchResultDto([], ["audius"]);
        var cache = new FakeCache();
        await cache.SetAsync("search:night:*:True:25", cached, TimeSpan.FromHours(6), CancellationToken.None);
        var source = new FakeSource("audius", 10, [NightRide("audius", "A1")]);
        var handler = new SearchTracksHandler(
            new FakeCatalog([source]),
            new TrackMatcher(),
            new FakeTracks(),
            cache,
            NullLogger<SearchTracksHandler>.Instance);

        var result = await handler.Handle(
            new SearchTracksQuery("night", null, true, 25),
            CancellationToken.None);

        Assert.Same(cached, result);
        Assert.Equal(0, source.Calls);
    }

    [Fact]
    public async Task Handle_times_out_slow_source()
    {
        var slow = new FakeSource("slow", 10, [NightRide("slow", "S1")], delay: TimeSpan.FromSeconds(30));
        var handler = new SearchTracksHandler(
            new FakeCatalog([slow]),
            new TrackMatcher(),
            new FakeTracks(),
            new FakeCache(),
            NullLogger<SearchTracksHandler>.Instance);

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var result = await handler.Handle(new SearchTracksQuery("night", null, true, 10), cts.Token);

        Assert.Empty(result.Results);
        Assert.Equal(["slow"], result.DegradedSources);
    }

    private static SourceCandidate NightRide(string source, string id) =>
        new(source, id, "Night Ride", ["Artist"], 210_000, null, "USRC17607839", null, 320, true, true, 10);

    private sealed class FakeCatalog : IMusicSourceCatalog
    {
        private readonly IReadOnlyList<ISearchableSource> _sources;

        public FakeCatalog(IReadOnlyList<ISearchableSource> sources)
        {
            _sources = sources;
        }

        public IReadOnlyList<ISearchableSource> GetEnabled(bool adFreeOnly, IReadOnlyList<string>? sourceKeys) =>
            _sources;
    }

    private sealed class FakeSource : ISearchableSource
    {
        private readonly IReadOnlyList<SourceCandidate> _hits;
        private readonly bool _throwOnSearch;
        private readonly TimeSpan _delay;

        public FakeSource(
            string key,
            int priority,
            IReadOnlyList<SourceCandidate>? hits,
            bool throwOnSearch = false,
            TimeSpan? delay = null)
        {
            Key = key;
            Priority = priority;
            _hits = hits ?? [];
            _throwOnSearch = throwOnSearch;
            _delay = delay ?? TimeSpan.Zero;
        }

        public string Key { get; }
        public int Priority { get; }
        public int Calls { get; private set; }

        public async Task<IReadOnlyList<SourceCandidate>> SearchAsync(
            string text,
            IReadOnlyList<string> types,
            int limit,
            CancellationToken cancellationToken)
        {
            Calls++;
            if (_throwOnSearch)
            {
                throw new InvalidOperationException("source down");
            }

            if (_delay > TimeSpan.Zero)
            {
                await Task.Delay(_delay, cancellationToken);
            }

            return _hits;
        }
    }

    private sealed class FakeTracks : ITrackSearchRepository
    {
        public Guid LastId { get; private set; } = Guid.NewGuid();

        public Task<Guid> UpsertAsync(
            IReadOnlyList<SourceCandidate> cluster,
            IReadOnlyDictionary<string, double> confidenceBySourceKey,
            CancellationToken cancellationToken)
        {
            LastId = Guid.NewGuid();
            return Task.FromResult(LastId);
        }
    }

    private sealed class FakeCache : ICacheService
    {
        public Dictionary<string, object> Stored { get; } = new(StringComparer.Ordinal);

        public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken)
        {
            if (Stored.TryGetValue(key, out var value) && value is T typed)
            {
                return Task.FromResult<T?>(typed);
            }

            return Task.FromResult<T?>(default);
        }

        public Task SetAsync<T>(string key, T value, TimeSpan timeToLive, CancellationToken cancellationToken)
        {
            Stored[key] = value!;
            return Task.CompletedTask;
        }
    }
}
