using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sonora.Application.Streaming;
using Sonora.Sources.Abstractions;
using Sonora.Sources.Exceptions;
using Sonora.Sources.Http;

namespace Sonora.Sources.Audius;

public sealed class AudiusMusicSource : HttpMusicSource
{
    public const string SourceKey = "audius";
    private static readonly TimeSpan HostCacheDuration = TimeSpan.FromHours(1);

    private readonly AudiusOptions _options;
    private readonly IAudiusNodeSelector _nodeSelector;
    private readonly TimeProvider _timeProvider;
    private readonly SemaphoreSlim _hostLock = new(1, 1);

    private IReadOnlyList<Uri> _cachedNodes = [];
    private DateTimeOffset _cacheExpiresAt = DateTimeOffset.MinValue;
    private Uri? _currentHost;

    public AudiusMusicSource(
        HttpClient httpClient,
        IOptions<AudiusOptions> options,
        IAudiusNodeSelector nodeSelector,
        TimeProvider timeProvider,
        ILogger<AudiusMusicSource> logger)
        : base(httpClient, logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        _options = options.Value;
        _nodeSelector = nodeSelector ?? throw new ArgumentNullException(nameof(nodeSelector));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));

        if (string.IsNullOrWhiteSpace(_options.AppName))
        {
            _options.AppName = "Sonora";
        }
    }

    public override string Key => SourceKey;
    public override int Priority => 10;
    public override bool IsAdFree => true;
    public override bool SupportsOffline => true;
    public override SourceCapabilities Caps =>
        SourceCapabilities.Search | SourceCapabilities.Stream | SourceCapabilities.Metadata;

    public override async Task<IReadOnlyList<TrackCandidate>> SearchAsync(
        SearchQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        var response = await GetV1JsonAsync<AudiusTrackListResponse>(
                "/v1/tracks/search",
                new Dictionary<string, string?>
                {
                    ["query"] = query.Text,
                    ["limit"] = Math.Clamp(query.Limit, 1, 100).ToString()
                },
                cancellationToken)
            .ConfigureAwait(false);

        return (response.Data ?? [])
            .Where(track => !string.IsNullOrWhiteSpace(track.Id))
            .Select(AudiusTrackMapper.ToCandidate)
            .ToArray();
    }

    public override async Task<TrackMetadata> GetMetadataAsync(
        string sourceTrackId,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceTrackId);

        var response = await GetV1JsonAsync<AudiusTrackResponse>(
                $"/v1/tracks/{Uri.EscapeDataString(sourceTrackId)}",
                new Dictionary<string, string?>(),
                cancellationToken)
            .ConfigureAwait(false);

        if (response.Data is null || string.IsNullOrWhiteSpace(response.Data.Id))
        {
            throw new SourceUnavailableException(Key, 200, $"Source '{Key}' returned no track metadata.");
        }

        return AudiusTrackMapper.ToMetadata(response.Data);
    }

    public override async Task<PlaybackHandle> ResolveStreamAsync(
        string sourceTrackId,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceTrackId);

        var host = await ResolveHostAsync(exclude: null, cancellationToken).ConfigureAwait(false);
        var uri = BuildV1Uri(host, $"/v1/tracks/{Uri.EscapeDataString(sourceTrackId)}/stream", new Dictionary<string, string?>());
        return new PlaybackHandle.DirectStream(uri, "audio/mpeg", Bitrate: null, ExpiresAt: null);
    }

    private async Task<T> GetV1JsonAsync<T>(
        string path,
        IReadOnlyDictionary<string, string?> query,
        CancellationToken cancellationToken)
    {
        Uri? failedHost = null;

        for (var attempt = 0; attempt < 2; attempt++)
        {
            var host = await ResolveHostAsync(failedHost, cancellationToken).ConfigureAwait(false);
            var uri = BuildV1Uri(host, path, query);
            Logger.LogDebug("Audius GET {Uri}", uri);

            using var request = CreateRequest(uri);
            using var response = await HttpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken)
                .ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                return await ReadJsonAsync<T>(response, cancellationToken).ConfigureAwait(false);
            }

            if (attempt == 0 && IsFailoverStatus(response.StatusCode))
            {
                Logger.LogWarning(
                    "Audius node {Host} failed with HTTP {Status}; selecting another discovery node.",
                    host,
                    (int)response.StatusCode);
                failedHost = host;
                InvalidateHostCache();
                continue;
            }

            EnsureSuccessStatusCode(response);
        }

        throw new SourceUnavailableException(Key, null, $"Source '{Key}' is unavailable.");
    }

    private async Task<Uri> ResolveHostAsync(Uri? exclude, CancellationToken cancellationToken)
    {
        await _hostLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var now = _timeProvider.GetUtcNow();
            if (_cachedNodes.Count == 0 || now >= _cacheExpiresAt)
            {
                _cachedNodes = await FetchDiscoveryNodesAsync(cancellationToken).ConfigureAwait(false);
                _cacheExpiresAt = now + HostCacheDuration;
                _currentHost = null;
            }

            _currentHost = _nodeSelector.Select(_cachedNodes, exclude ?? _currentHost);
            return _currentHost;
        }
        finally
        {
            _hostLock.Release();
        }
    }

    private void InvalidateHostCache()
    {
        _cachedNodes = [];
        _cacheExpiresAt = DateTimeOffset.MinValue;
        _currentHost = null;
    }

    private async Task<IReadOnlyList<Uri>> FetchDiscoveryNodesAsync(CancellationToken cancellationToken)
    {
        var discoveryUri = new Uri(_options.DiscoveryUrl);
        Logger.LogDebug("Audius discovery GET {Uri}", discoveryUri);

        using var request = CreateRequest(discoveryUri);
        using var response = await HttpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
        var payload = await ReadJsonAsync<AudiusDiscoveryResponse>(response, cancellationToken).ConfigureAwait(false);
        var nodes = (payload.Data ?? [])
            .Select(ParseNode)
            .Where(uri => uri is not null)
            .Select(uri => uri!)
            .ToArray();

        if (nodes.Length == 0)
        {
            throw new SourceUnavailableException(Key, (int)response.StatusCode, "Audius discovery returned no nodes.");
        }

        return nodes;
    }

    private HttpRequestMessage CreateRequest(Uri uri)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, uri);
        if (!string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            request.Headers.TryAddWithoutValidation("x-api-key", _options.ApiKey);
        }

        return request;
    }

    private Uri BuildV1Uri(Uri host, string path, IReadOnlyDictionary<string, string?> query)
    {
        var builder = new UriBuilder(host.GetLeftPart(UriPartial.Authority) + path);
        var pairs = query
            .Where(pair => !string.IsNullOrWhiteSpace(pair.Value))
            .Select(pair => $"{Uri.EscapeDataString(pair.Key)}={Uri.EscapeDataString(pair.Value!)}")
            .Append($"app_name={Uri.EscapeDataString(_options.AppName)}")
            .ToArray();
        builder.Query = string.Join("&", pairs);
        return builder.Uri;
    }

    private static Uri? ParseNode(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) ? uri : null;

    private static bool IsFailoverStatus(HttpStatusCode statusCode) =>
        (int)statusCode >= 500 || statusCode is HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests;
}
