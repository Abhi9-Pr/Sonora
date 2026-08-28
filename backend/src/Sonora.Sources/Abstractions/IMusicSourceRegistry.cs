namespace Sonora.Sources.Abstractions;

public interface IMusicSourceRegistry
{
    IReadOnlyList<IMusicSource> GetAll();

    IMusicSource Get(string key);

    IReadOnlyList<IMusicSource> GetEnabled(bool adFreeOnly);
}
