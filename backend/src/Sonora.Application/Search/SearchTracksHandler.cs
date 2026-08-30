using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using Sonora.Application.Common.Caching;
using Sonora.Domain;

namespace Sonora.Application.Search;

public sealed class SearchTracksHandler : IRequestHandler<SearchTracksQuery, SearchResultDto>
{
    public static readonly TimeSpan SourceTimeout = TimeSpan.FromSeconds(3);
    public static readonly TimeSpan CacheDuration = TimeSpan.FromHours(6);

    private readonly IMusicSourceCatalog _catalog;
    private readonly ITrackMatcher _matcher;
    private readonly ITrackSearchRepository _tracks;
    private readonly ICacheService _cache;
    private readonly ILogger<SearchTracksHandler> _logger;

    public SearchTracksHandler(
        IMusicSourceCatalog catalog,
        ITrackMatcher matcher,
        ITrackSearchRepository tracks,
        ICacheService cache,
        ILogger<SearchTracksHandler> logger)
    {
        _catalog = catalog;
        _matcher = matcher;
        _tracks = tracks;
        _cache = cache;
        _logger = logger;
    }

    public async Task<SearchResultDto> Handle(SearchTracksQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = BuildCacheKey(request);
        var cached = await TryGetCacheAsync(cacheKey, cancellationToken).ConfigureAwait(false);
        if (cached is not null)
        {
            return cached;
        }

        var sources = _catalog.GetEnabled(request.AdFreeOnly, request.Sources);
        var types = request.Types is { Length: > 0 } ? request.Types : ["track"];
        var searches = sources
            .Select(source => SearchSourceAsync(source, request.Text, types, request.Limit, cancellationToken))
            .ToArray();
        var batches = await Task.WhenAll(searches).ConfigureAwait(false);

        var degraded = batches
            .Where(batch => batch.Failed)
            .Select(batch => batch.SourceKey)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var hits = batches.SelectMany(batch => batch.Hits).ToArray();
        var clusters = _matcher.Cluster(hits);
        var results = new List<SearchTrackDto>(clusters.Count);

        foreach (var cluster in clusters)
        {
            var canonical = ChooseCanonical(cluster);
            var confidence = cluster
                .GroupBy(candidate => candidate.SourceKey, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    group => group.Key,
                    group => _matcher.Confidence(group.First(), canonical),
                    StringComparer.OrdinalIgnoreCase);
            var trackId = await _tracks.UpsertAsync(cluster, confidence, cancellationToken).ConfigureAwait(false);
            results.Add(ToDto(trackId, cluster, canonical, confidence, sources));
        }

        var payload = new SearchResultDto(results, degraded);
        await TrySetCacheAsync(cacheKey, payload, cancellationToken).ConfigureAwait(false);
        return payload;
    }

    private async Task<SourceBatch> SearchSourceAsync(
        ISearchableSource source,
        string text,
        IReadOnlyList<string> types,
        int limit,
        CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(SourceTimeout);
        var started = Stopwatch.StartNew();
        try
        {
            var hits = await source.SearchAsync(text, types, limit, timeout.Token).ConfigureAwait(false);
            _logger.LogInformation(
                "Source {SourceKey} SearchAsync completed in {ElapsedMs} ms ({HitCount} hits).",
                source.Key,
                started.ElapsedMilliseconds,
                hits.Count);
            return new SourceBatch(source.Key, hits, Failed: false);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            _logger.LogWarning(
                exception,
                "Search source {SourceKey} failed after {ElapsedMs} ms.",
                source.Key,
                started.ElapsedMilliseconds);
            return new SourceBatch(source.Key, [], Failed: true);
        }
    }

    private async Task<SearchResultDto?> TryGetCacheAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            return await _cache.GetAsync<SearchResultDto>(key, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Search cache get failed for {CacheKey}.", key);
            return null;
        }
    }

    private async Task TrySetCacheAsync(string key, SearchResultDto value, CancellationToken cancellationToken)
    {
        try
        {
            await _cache.SetAsync(key, value, CacheDuration, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Search cache set failed for {CacheKey}.", key);
        }
    }

    private static SearchTrackDto ToDto(
        Guid trackId,
        IReadOnlyList<SourceCandidate> cluster,
        SourceCandidate canonical,
        IReadOnlyDictionary<string, double> confidence,
        IReadOnlyList<ISearchableSource> sources)
    {
        var priority = sources.ToDictionary(source => source.Key, source => source.Priority, StringComparer.OrdinalIgnoreCase);
        var sourceDtos = cluster
            .GroupBy(candidate => candidate.SourceKey, StringComparer.OrdinalIgnoreCase)
            .Select(group =>
            {
                var candidate = group.First();
                return new SearchSourceDto(
                    candidate.SourceKey,
                    candidate.IsAdFree,
                    candidate.Bitrate,
                    confidence[candidate.SourceKey]);
            })
            .ToArray();

        var bestSource = sourceDtos
            .OrderByDescending(dto => dto.Confidence)
            .ThenBy(dto => priority.GetValueOrDefault(dto.Key, int.MaxValue))
            .Select(dto => dto.Key)
            .First();

        var artists = cluster
            .SelectMany(candidate => candidate.ArtistNames)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return new SearchTrackDto(
            trackId,
            canonical.Title,
            artists,
            canonical.DurationMs,
            canonical.ArtworkUrl,
            sourceDtos,
            bestSource);
    }

    private static SourceCandidate ChooseCanonical(IReadOnlyList<SourceCandidate> cluster) =>
        cluster
            .OrderByDescending(candidate => !string.IsNullOrWhiteSpace(candidate.Isrc))
            .ThenByDescending(candidate => candidate.RawPopularity ?? 0)
            .First();

    private static string BuildCacheKey(SearchTracksQuery request)
    {
        var sources = request.Sources is { Length: > 0 }
            ? string.Join(",", request.Sources.Select(source => source.Trim().ToLowerInvariant()).OrderBy(source => source, StringComparer.Ordinal))
            : "*";
        return $"search:{TextNormalizer.Normalize(request.Text)}:{sources}:{request.AdFreeOnly}:{request.Limit}";
    }

    private sealed record SourceBatch(string SourceKey, IReadOnlyList<SourceCandidate> Hits, bool Failed);
}
