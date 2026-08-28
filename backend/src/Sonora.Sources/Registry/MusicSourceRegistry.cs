using Sonora.Sources.Abstractions;

namespace Sonora.Sources.Registry;

public sealed class MusicSourceRegistry : IMusicSourceRegistry
{
    private readonly IReadOnlyList<IMusicSource> _sources;

    public MusicSourceRegistry(IEnumerable<IMusicSource> sources)
    {
        ArgumentNullException.ThrowIfNull(sources);
        _sources = sources
            .OrderBy(source => source.Priority)
            .ThenBy(source => source.Key, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public IReadOnlyList<IMusicSource> GetAll() => _sources;

    public IMusicSource Get(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var match = _sources.FirstOrDefault(source =>
            string.Equals(source.Key, key, StringComparison.OrdinalIgnoreCase));

        if (match is null)
        {
            throw new KeyNotFoundException($"No music source registered with key '{key}'.");
        }

        return match;
    }

    public IReadOnlyList<IMusicSource> GetEnabled(bool adFreeOnly) =>
        adFreeOnly
            ? _sources.Where(source => source.IsAdFree).ToArray()
            : _sources;
}
