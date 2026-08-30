using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sonora.Application.Streaming;
using Sonora.Sources;
using Sonora.Sources.Abstractions;
using Sonora.Sources.Registry;
using Xunit;

namespace Sonora.Sources.Tests;

public sealed class MusicSourceRegistryTests
{
    [Fact]
    public void GetAll_orders_by_priority_then_key()
    {
        var lowerPriority = new FakeSource("zulu", priority: 2, adFree: true);
        var higherPriority = new FakeSource("alpha", priority: 1, adFree: false);
        var samePriorityLaterKey = new FakeSource("beta", priority: 1, adFree: true);

        var registry = new MusicSourceRegistry([lowerPriority, samePriorityLaterKey, higherPriority]);

        Assert.Equal(["alpha", "beta", "zulu"], registry.GetAll().Select(source => source.Key).ToArray());
    }

    [Fact]
    public void GetEnabled_adFreeOnly_filters_and_keeps_priority_order()
    {
        var ads = new FakeSource("ads", priority: 1, adFree: false);
        var free = new FakeSource("free", priority: 5, adFree: true);
        var freeFirst = new FakeSource("free-first", priority: 0, adFree: true);

        var registry = new MusicSourceRegistry([ads, free, freeFirst]);

        var enabled = registry.GetEnabled(adFreeOnly: true);

        Assert.Equal(["free-first", "free"], enabled.Select(source => source.Key).ToArray());
        Assert.All(enabled, source => Assert.True(source.IsAdFree));
    }

    [Fact]
    public void GetEnabled_false_returns_all_sources()
    {
        var ads = new FakeSource("ads", priority: 1, adFree: false);
        var free = new FakeSource("free", priority: 2, adFree: true);

        var registry = new MusicSourceRegistry([free, ads]);

        Assert.Equal(["ads", "free"], registry.GetEnabled(adFreeOnly: false).Select(source => source.Key).ToArray());
    }

    [Fact]
    public void Registry_resolves_all_IMusicSource_from_DI()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IMusicSource>(new FakeSource("second", priority: 20, adFree: true));
        services.AddSingleton<IMusicSource>(new FakeSource("first", priority: 10, adFree: false));
        services.AddSources(new ConfigurationBuilder().Build());

        using var provider = services.BuildServiceProvider();
        var registry = provider.GetRequiredService<IMusicSourceRegistry>();

        Assert.Equal(["first", "second"], registry.GetAll().Select(source => source.Key).ToArray());
        Assert.Equal("first", registry.Get("FIRST").Key);
        Assert.Equal(["second"], registry.GetEnabled(adFreeOnly: true).Select(source => source.Key).ToArray());
    }

    private sealed class FakeSource : IMusicSource
    {
        public FakeSource(string key, int priority, bool adFree)
        {
            Key = key;
            Priority = priority;
            IsAdFree = adFree;
        }

        public string Key { get; }
        public int Priority { get; }
        public bool IsAdFree { get; }
        public bool SupportsOffline => false;
        public SourceCapabilities Caps => SourceCapabilities.Search;

        public Task<IReadOnlyList<TrackCandidate>> SearchAsync(SearchQuery query, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<PlaybackHandle> ResolveStreamAsync(string sourceTrackId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<TrackMetadata> GetMetadataAsync(string sourceTrackId, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
