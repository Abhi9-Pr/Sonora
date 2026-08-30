namespace Sonora.Sources.Health;

public interface ISourceCircuitProbe
{
    string Key { get; }

    bool IsCircuitOpen { get; }
}
