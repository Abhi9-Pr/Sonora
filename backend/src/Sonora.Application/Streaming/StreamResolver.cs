using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Sonora.Application.Common;
using Sonora.Application.Common.Caching;
using Sonora.Application.Common.Exceptions;
using Sonora.Domain.ValueObjects;

namespace Sonora.Application.Streaming;

public sealed class StreamResolver : IStreamResolver
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

    private readonly ITrackStreamRepository _tracks;
    private readonly IStreamSourceCatalog _catalog;
    private readonly ISourceHealth _health;
    private readonly ILocalStreamResolver _local;
    private readonly ICacheService _cache;
    private readonly ILogger<StreamResolver> _logger;

    public StreamResolver(
        ITrackStreamRepository tracks,
        IStreamSourceCatalog catalog,
        ISourceHealth health,
        ILocalStreamResolver local,
        ICacheService cache,
        ILogger<StreamResolver> logger)
    {
        _tracks = tracks;
        _catalog = catalog;
        _health = health;
        _local = local;
        _cache = cache;
        _logger = logger;
    }

    public async Task<Result<PlaybackHandle>> ResolveAsync(
        Guid trackId,
        UserPreferences prefs,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(prefs);

        var cacheKey = CacheKey(trackId, prefs.AdFreeOnly);
        var cached = await TryGetCacheAsync(cacheKey, cancellationToken).ConfigureAwait(false);
        if (cached is not null)
        {
            return new Result<PlaybackHandle>.Ok(cached);
        }

        var track = await _tracks.FindAsync(trackId, cancellationToken).ConfigureAwait(false);
        if (track is null)
        {
            throw new NotFoundException($"Track '{trackId}' was not found.");
        }

        var local = await _local.ResolveAsync(trackId, cancellationToken).ConfigureAwait(false);
        if (local is not null)
        {
            await TrySetCacheAsync(cacheKey, local, cancellationToken).ConfigureAwait(false);
            return new Result<PlaybackHandle>.Ok(local);
        }

        var bindings = track.Bindings
            .GroupBy(binding => binding.SourceKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

        var linkedSources = _catalog.GetAll()
            .Where(source => bindings.ContainsKey(source.Key))
            .ToArray();

        var adFree = linkedSources.Where(source => source.IsAdFree);
        var adSupported = linkedSources.Where(source => !source.IsAdFree);
        var chain = prefs.AdFreeOnly ? adFree : adFree.Concat(adSupported);

        foreach (var source in chain)
        {
            if (_health.IsCircuitOpen(source.Key))
            {
                _logger.LogInformation("Skipping source {SourceKey}; circuit breaker is open.", source.Key);
                continue;
            }

            try
            {
                var started = Stopwatch.StartNew();
                var handle = await source
                    .ResolveStreamAsync(bindings[source.Key].SourceTrackId, cancellationToken)
                    .ConfigureAwait(false);
                _logger.LogInformation(
                    "Source {SourceKey} ResolveStreamAsync completed in {ElapsedMs} ms.",
                    source.Key,
                    started.ElapsedMilliseconds);
                await TrySetCacheAsync(cacheKey, handle, cancellationToken).ConfigureAwait(false);
                return new Result<PlaybackHandle>.Ok(handle);
            }
            catch (Exception exception) when (exception is not OperationCanceledException and not OutOfMemoryException)
            {
                _logger.LogWarning(exception, "Stream resolve failed for source {SourceKey}.", source.Key);
            }
        }

        var availableWithAds = track.Bindings
            .Where(binding => !binding.IsAdFree)
            .Select(binding => binding.SourceKey)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (availableWithAds.Length > 0)
        {
            return new Result<PlaybackHandle>.NoAdFreeSource(availableWithAds);
        }

        return new Result<PlaybackHandle>.Unavailable();
    }

    public static string CacheKey(Guid trackId, bool adFreeOnly) => $"stream:{trackId}:{adFreeOnly}";

    private async Task<PlaybackHandle?> TryGetCacheAsync(string key, CancellationToken cancellationToken)
    {
        try
        {
            return await _cache.GetAsync<PlaybackHandle>(key, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Stream cache get failed for {CacheKey}.", key);
            return null;
        }
    }

    private async Task TrySetCacheAsync(string key, PlaybackHandle value, CancellationToken cancellationToken)
    {
        try
        {
            await _cache.SetAsync(key, value, CacheDuration, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Stream cache set failed for {CacheKey}.", key);
        }
    }
}
