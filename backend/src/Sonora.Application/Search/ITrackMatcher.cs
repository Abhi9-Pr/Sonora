namespace Sonora.Application.Search;

public interface ITrackMatcher
{
    bool IsSameWork(SourceCandidate left, SourceCandidate right);

    double Confidence(SourceCandidate left, SourceCandidate right);

    IReadOnlyList<IReadOnlyList<SourceCandidate>> Cluster(IReadOnlyList<SourceCandidate> candidates);
}
