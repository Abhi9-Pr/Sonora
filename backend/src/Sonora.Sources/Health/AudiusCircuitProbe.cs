using Polly.CircuitBreaker;
using Sonora.Sources.Audius;

namespace Sonora.Sources.Health;

public sealed class AudiusCircuitProbe : ISourceCircuitProbe
{
    public string Key => AudiusMusicSource.SourceKey;

    public bool IsCircuitOpen =>
        AudiusHttpPolicies.CircuitBreaker.CircuitState is CircuitState.Open or CircuitState.Isolated;
}
