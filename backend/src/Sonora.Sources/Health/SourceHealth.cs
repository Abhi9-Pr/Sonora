using Sonora.Application.Streaming;

namespace Sonora.Sources.Health;

public sealed class SourceHealth : ISourceHealth
{
    private readonly IReadOnlyList<ISourceCircuitProbe> _probes;

    public SourceHealth(IEnumerable<ISourceCircuitProbe> probes)
    {
        _probes = probes.ToArray();
    }

    public bool IsCircuitOpen(string sourceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceKey);

        var probe = _probes.FirstOrDefault(candidate =>
            string.Equals(candidate.Key, sourceKey, StringComparison.OrdinalIgnoreCase));
        return probe?.IsCircuitOpen ?? false;
    }
}
