namespace Sonora.Application.Streaming;

public sealed record TrackSourceBinding(string SourceKey, string SourceTrackId, bool IsAdFree);

public sealed record TrackStreamRecord(Guid Id, IReadOnlyList<TrackSourceBinding> Bindings);

public interface ITrackStreamRepository
{
    Task<TrackStreamRecord?> FindAsync(Guid trackId, CancellationToken cancellationToken);
}
