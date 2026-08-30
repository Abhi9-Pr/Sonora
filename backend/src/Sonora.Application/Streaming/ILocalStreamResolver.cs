namespace Sonora.Application.Streaming;

public interface ILocalStreamResolver
{
    Task<PlaybackHandle?> ResolveAsync(Guid trackId, CancellationToken cancellationToken);
}

public sealed class NullLocalStreamResolver : ILocalStreamResolver
{
    public Task<PlaybackHandle?> ResolveAsync(Guid trackId, CancellationToken cancellationToken)
    {
        _ = trackId;
        _ = cancellationToken;
        return Task.FromResult<PlaybackHandle?>(null);
    }
}
