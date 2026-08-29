namespace Sonora.Application.Search;

public interface ISearchableSource
{
    string Key { get; }
    int Priority { get; }

    Task<IReadOnlyList<SourceCandidate>> SearchAsync(
        string text,
        IReadOnlyList<string> types,
        int limit,
        CancellationToken cancellationToken);
}

public interface IMusicSourceCatalog
{
    IReadOnlyList<ISearchableSource> GetEnabled(bool adFreeOnly, IReadOnlyList<string>? sourceKeys);
}
