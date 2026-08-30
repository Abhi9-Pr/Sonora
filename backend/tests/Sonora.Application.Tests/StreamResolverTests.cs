using Microsoft.Extensions.Logging.Abstractions;
using Sonora.Application.Common;
using Sonora.Application.Common.Caching;
using Sonora.Application.Common.Exceptions;
using Sonora.Application.Streaming;
using Sonora.Domain.ValueObjects;
using Sonora.Sources.Abstractions;
using Xunit;

namespace Sonora.Application.Tests;

public sealed class StreamResolverTests
{
    private static readonly Guid TrackId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");

    [Fact]
    public async Task Resolve_returns_cached_handle_without_calling_sources()
    {
        var handle = Direct("https://cdn.example/a.mp3");
        var cache = new FakeCache();
        await cache.SetAsync(StreamResolver.CacheKey(TrackId, true), handle, TimeSpan.FromHours(24), CancellationToken.None);
        var audius = FakeSource.AdFree("audius", 10);
        var resolver = CreateResolver(cache: cache, sources: [audius], bindings: [Bind("audius")]);

        var result = await resolver.ResolveAsync(TrackId, Prefs(adFreeOnly: true), CancellationToken.None);

        var ok = Assert.IsType<Result<PlaybackHandle>.Ok>(result);
        Assert.Same(handle, ok.Value);
        Assert.Equal(0, audius.Calls);
    }

    [Fact]
    public async Task Resolve_throws_when_track_is_missing()
    {
        var resolver = CreateResolver(track: null, sources: [FakeSource.AdFree("audius", 10)]);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            resolver.ResolveAsync(TrackId, Prefs(true), CancellationToken.None));
    }

    [Fact]
    public async Task Resolve_prefers_local_offline_hook_over_remote_sources()
    {
        var localHandle = new PlaybackHandle.LocalFile("/cache/track.mp3");
        var audius = FakeSource.AdFree("audius", 10);
        var resolver = CreateResolver(
            sources: [audius],
            bindings: [Bind("audius")],
            local: new FakeLocal(localHandle));

        var result = await resolver.ResolveAsync(TrackId, Prefs(true), CancellationToken.None);

        var ok = Assert.IsType<Result<PlaybackHandle>.Ok>(result);
        Assert.Same(localHandle, ok.Value);
        Assert.Equal(0, audius.Calls);
    }

    [Fact]
    public async Task Resolve_tries_ad_free_sources_by_priority()
    {
        var later = FakeSource.AdFree("audius", priority: 10, handle: Direct("https://cdn.example/audius.mp3"));
        var earlier = FakeSource.AdFree("jamendo", priority: 5, handle: Direct("https://cdn.example/jamendo.mp3"));
        var resolver = CreateResolver(
            sources: [later, earlier],
            bindings: [Bind("audius"), Bind("jamendo")]);

        var result = await resolver.ResolveAsync(TrackId, Prefs(true), CancellationToken.None);

        var ok = Assert.IsType<Result<PlaybackHandle>.Ok>(result);
        var stream = Assert.IsType<PlaybackHandle.DirectStream>(ok.Value);
        Assert.Equal("https://cdn.example/jamendo.mp3", stream.Uri.AbsoluteUri);
        Assert.Equal(1, earlier.Calls);
        Assert.Equal(0, later.Calls);
    }

    [Fact]
    public async Task Resolve_skips_source_with_open_circuit()
    {
        var open = FakeSource.AdFree("audius", 10);
        var fallback = FakeSource.AdFree("jamendo", 20, Direct("https://cdn.example/jamendo.mp3"));
        var resolver = CreateResolver(
            sources: [open, fallback],
            bindings: [Bind("audius"), Bind("jamendo")],
            health: new FakeHealth("audius"));

        var result = await resolver.ResolveAsync(TrackId, Prefs(true), CancellationToken.None);

        Assert.IsType<Result<PlaybackHandle>.Ok>(result);
        Assert.Equal(0, open.Calls);
        Assert.Equal(1, fallback.Calls);
    }

    [Fact]
    public async Task Resolve_continues_when_a_source_throws()
    {
        var broken = FakeSource.AdFree("audius", 10, throwOnResolve: true);
        var fallback = FakeSource.AdFree("jamendo", 20, Direct("https://cdn.example/jamendo.mp3"));
        var resolver = CreateResolver(
            sources: [broken, fallback],
            bindings: [Bind("audius"), Bind("jamendo")]);

        var result = await resolver.ResolveAsync(TrackId, Prefs(true), CancellationToken.None);

        Assert.IsType<Result<PlaybackHandle>.Ok>(result);
        Assert.Equal(1, broken.Calls);
        Assert.Equal(1, fallback.Calls);
    }

    [Fact]
    public async Task Resolve_ad_free_only_does_not_call_ad_supported_sources()
    {
        var audius = FakeSource.AdFree("audius", 10, throwOnResolve: true);
        var youtube = FakeSource.Ads("youtube", 30, new PlaybackHandle.YouTubeVideo("abc", true));
        var resolver = CreateResolver(
            sources: [audius, youtube],
            bindings: [Bind("audius"), Bind("youtube", isAdFree: false)]);

        var result = await resolver.ResolveAsync(TrackId, Prefs(adFreeOnly: true), CancellationToken.None);

        var none = Assert.IsType<Result<PlaybackHandle>.NoAdFreeSource>(result);
        Assert.Equal(["youtube"], none.AvailableWithAds);
        Assert.Equal(0, youtube.Calls);
    }

    [Fact]
    public async Task Resolve_uses_ad_supported_sources_when_ad_free_only_is_false()
    {
        var audius = FakeSource.AdFree("audius", 10, throwOnResolve: true);
        var youtube = FakeSource.Ads("youtube", 30, new PlaybackHandle.YouTubeVideo("abc", true));
        var resolver = CreateResolver(
            sources: [audius, youtube],
            bindings: [Bind("audius"), Bind("youtube", isAdFree: false)]);

        var result = await resolver.ResolveAsync(TrackId, Prefs(adFreeOnly: false), CancellationToken.None);

        var ok = Assert.IsType<Result<PlaybackHandle>.Ok>(result);
        var video = Assert.IsType<PlaybackHandle.YouTubeVideo>(ok.Value);
        Assert.Equal("abc", video.Id);
        Assert.Equal(1, youtube.Calls);
    }

    [Fact]
    public async Task Resolve_returns_no_ad_free_source_when_ads_exist_and_nothing_resolves()
    {
        var youtube = FakeSource.Ads("youtube", 30, throwOnResolve: true);
        var resolver = CreateResolver(
            sources: [youtube],
            bindings: [Bind("youtube", isAdFree: false)]);

        var result = await resolver.ResolveAsync(TrackId, Prefs(adFreeOnly: false), CancellationToken.None);

        var none = Assert.IsType<Result<PlaybackHandle>.NoAdFreeSource>(result);
        Assert.Equal(["youtube"], none.AvailableWithAds);
    }

    [Fact]
    public async Task Resolve_returns_unavailable_when_no_ad_supported_fallback_exists()
    {
        var audius = FakeSource.AdFree("audius", 10, throwOnResolve: true);
        var resolver = CreateResolver(sources: [audius], bindings: [Bind("audius")]);

        var result = await resolver.ResolveAsync(TrackId, Prefs(true), CancellationToken.None);

        Assert.IsType<Result<PlaybackHandle>.Unavailable>(result);
    }

    [Fact]
    public async Task Resolve_skips_sources_that_are_not_linked_on_the_track()
    {
        var linked = FakeSource.AdFree("audius", 20, Direct("https://cdn.example/audius.mp3"));
        var unlinked = FakeSource.AdFree("jamendo", 5, Direct("https://cdn.example/jamendo.mp3"));
        var resolver = CreateResolver(sources: [unlinked, linked], bindings: [Bind("audius")]);

        var result = await resolver.ResolveAsync(TrackId, Prefs(true), CancellationToken.None);

        Assert.IsType<Result<PlaybackHandle>.Ok>(result);
        Assert.Equal(0, unlinked.Calls);
        Assert.Equal(1, linked.Calls);
    }

    [Fact]
    public async Task Resolve_lists_ad_supported_bindings_even_when_adapter_is_absent()
    {
        var audius = FakeSource.AdFree("audius", 10, throwOnResolve: true);
        var resolver = CreateResolver(
            sources: [audius],
            bindings: [Bind("audius"), Bind("youtube", isAdFree: false)]);

        var result = await resolver.ResolveAsync(TrackId, Prefs(true), CancellationToken.None);

        var none = Assert.IsType<Result<PlaybackHandle>.NoAdFreeSource>(result);
        Assert.Equal(["youtube"], none.AvailableWithAds);
    }

    [Fact]
    public async Task Resolve_caches_successful_remote_handles()
    {
        var cache = new FakeCache();
        var audius = FakeSource.AdFree("audius", 10, Direct("https://cdn.example/audius.mp3"));
        var resolver = CreateResolver(cache: cache, sources: [audius], bindings: [Bind("audius")]);

        await resolver.ResolveAsync(TrackId, Prefs(true), CancellationToken.None);

        Assert.True(cache.Stored.ContainsKey(StreamResolver.CacheKey(TrackId, true)));
    }

    [Fact]
    public async Task Handler_maps_query_flag_onto_preferences()
    {
        var audius = FakeSource.AdFree("audius", 10, Direct("https://cdn.example/audius.mp3"));
        var resolver = CreateResolver(sources: [audius], bindings: [Bind("audius")]);
        var handler = new ResolveStreamHandler(resolver);

        var result = await handler.Handle(new ResolveStreamQuery(TrackId, AdFreeOnly: true), CancellationToken.None);

        Assert.IsType<Result<PlaybackHandle>.Ok>(result);
    }

    private static StreamResolver CreateResolver(
        IReadOnlyList<FakeSource>? sources = null,
        IReadOnlyList<TrackSourceBinding>? bindings = null,
        TrackStreamRecord? track = default,
        ICacheService? cache = null,
        ISourceHealth? health = null,
        ILocalStreamResolver? local = null)
    {
        var resolvedTrack = track;
        if (resolvedTrack is null && bindings is not null)
        {
            resolvedTrack = new TrackStreamRecord(TrackId, bindings);
        }

        return new StreamResolver(
            new FakeTracks(resolvedTrack),
            new FakeCatalog(sources ?? []),
            health ?? new FakeHealth(),
            local ?? new NullLocalStreamResolver(),
            cache ?? new FakeCache(),
            NullLogger<StreamResolver>.Instance);
    }

    private static UserPreferences Prefs(bool adFreeOnly) => UserPreferences.Create(adFreeOnly);

    private static TrackSourceBinding Bind(string key, bool isAdFree = true) =>
        new(key, $"{key}-id", isAdFree);

    private static PlaybackHandle.DirectStream Direct(string url) =>
        new(new Uri(url), "audio/mpeg", 320, null);

    private sealed class FakeCatalog : IStreamSourceCatalog
    {
        private readonly IReadOnlyList<IStreamSource> _sources;

        public FakeCatalog(IReadOnlyList<IMusicSource> sources)
        {
            _sources = sources
                .Where(source => source.Caps.HasFlag(SourceCapabilities.Stream))
                .OrderBy(source => source.Priority)
                .ThenBy(source => source.Key, StringComparer.OrdinalIgnoreCase)
                .Select(source => (IStreamSource)new Adapter(source))
                .ToArray();
        }

        public IReadOnlyList<IStreamSource> GetAll() => _sources;

        private sealed class Adapter : IStreamSource
        {
            private readonly IMusicSource _source;

            public Adapter(IMusicSource source) => _source = source;

            public string Key => _source.Key;
            public int Priority => _source.Priority;
            public bool IsAdFree => _source.IsAdFree;

            public Task<PlaybackHandle> ResolveStreamAsync(string sourceTrackId, CancellationToken cancellationToken) =>
                _source.ResolveStreamAsync(sourceTrackId, cancellationToken);
        }
    }

    private sealed class FakeSource : IMusicSource
    {
        private readonly PlaybackHandle? _handle;
        private readonly bool _throwOnResolve;

        private FakeSource(string key, int priority, bool adFree, PlaybackHandle? handle, bool throwOnResolve)
        {
            Key = key;
            Priority = priority;
            IsAdFree = adFree;
            _handle = handle ?? Direct($"https://cdn.example/{key}.mp3");
            _throwOnResolve = throwOnResolve;
        }

        public static FakeSource AdFree(
            string key,
            int priority,
            PlaybackHandle? handle = null,
            bool throwOnResolve = false) =>
            new(key, priority, adFree: true, handle, throwOnResolve);

        public static FakeSource Ads(
            string key,
            int priority,
            PlaybackHandle? handle = null,
            bool throwOnResolve = false) =>
            new(key, priority, adFree: false, handle, throwOnResolve);

        public string Key { get; }
        public int Priority { get; }
        public bool IsAdFree { get; }
        public bool SupportsOffline => false;
        public SourceCapabilities Caps => SourceCapabilities.Stream;
        public int Calls { get; private set; }

        public Task<IReadOnlyList<TrackCandidate>> SearchAsync(SearchQuery query, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<TrackMetadata> GetMetadataAsync(string sourceTrackId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<PlaybackHandle> ResolveStreamAsync(string sourceTrackId, CancellationToken cancellationToken)
        {
            Calls++;
            if (_throwOnResolve)
            {
                throw new InvalidOperationException($"{Key} down");
            }

            return Task.FromResult(_handle!);
        }
    }

    private sealed class FakeTracks : ITrackStreamRepository
    {
        private readonly TrackStreamRecord? _track;

        public FakeTracks(TrackStreamRecord? track) => _track = track;

        public Task<TrackStreamRecord?> FindAsync(Guid trackId, CancellationToken cancellationToken) =>
            Task.FromResult(_track);
    }

    private sealed class FakeHealth : ISourceHealth
    {
        private readonly HashSet<string> _open;

        public FakeHealth(params string[] openKeys)
        {
            _open = new HashSet<string>(openKeys, StringComparer.OrdinalIgnoreCase);
        }

        public bool IsCircuitOpen(string sourceKey) => _open.Contains(sourceKey);
    }

    private sealed class FakeLocal : ILocalStreamResolver
    {
        private readonly PlaybackHandle _handle;

        public FakeLocal(PlaybackHandle handle) => _handle = handle;

        public Task<PlaybackHandle?> ResolveAsync(Guid trackId, CancellationToken cancellationToken) =>
            Task.FromResult<PlaybackHandle?>(_handle);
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
