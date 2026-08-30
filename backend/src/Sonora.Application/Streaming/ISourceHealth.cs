namespace Sonora.Application.Streaming;

public interface ISourceHealth
{
    bool IsCircuitOpen(string sourceKey);
}
