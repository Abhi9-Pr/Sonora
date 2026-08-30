namespace Sonora.Application.Streaming;

public interface IStreamSource
{
    string Key { get; }
    int Priority { get; }
    bool IsAdFree { get; }

    Task<PlaybackHandle> ResolveStreamAsync(string sourceTrackId, CancellationToken cancellationToken);
}

public interface IStreamSourceCatalog
{
    IReadOnlyList<IStreamSource> GetAll();
}
