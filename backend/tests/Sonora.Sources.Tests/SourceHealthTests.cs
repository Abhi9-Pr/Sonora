using Sonora.Sources.Health;
using Xunit;

namespace Sonora.Sources.Tests;

public sealed class SourceHealthTests
{
    [Fact]
    public void IsCircuitOpen_is_false_when_no_probe_is_registered()
    {
        var health = new SourceHealth([]);

        Assert.False(health.IsCircuitOpen("audius"));
    }

    [Fact]
    public void IsCircuitOpen_uses_matching_probe_and_ignores_case()
    {
        var health = new SourceHealth([new StubProbe("audius", isOpen: true)]);

        Assert.True(health.IsCircuitOpen("AUDIUS"));
        Assert.False(health.IsCircuitOpen("youtube"));
    }

    [Fact]
    public void IsCircuitOpen_is_false_when_probe_reports_closed()
    {
        var health = new SourceHealth([new StubProbe("audius", isOpen: false)]);

        Assert.False(health.IsCircuitOpen("audius"));
    }

    private sealed class StubProbe : ISourceCircuitProbe
    {
        public StubProbe(string key, bool isOpen)
        {
            Key = key;
            IsCircuitOpen = isOpen;
        }

        public string Key { get; }
        public bool IsCircuitOpen { get; }
    }
}
