namespace Sonora.Application.Search;

public interface ITrackSearchRepository
{
    Task<Guid> UpsertAsync(
        IReadOnlyList<SourceCandidate> cluster,
        IReadOnlyDictionary<string, double> confidenceBySourceKey,
        CancellationToken cancellationToken);
}
