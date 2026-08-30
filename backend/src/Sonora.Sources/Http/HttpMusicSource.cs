using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Sonora.Application.Streaming;
using Sonora.Sources.Abstractions;
using Sonora.Sources.Exceptions;

namespace Sonora.Sources.Http;

public abstract class HttpMusicSource : IMusicSource
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    protected HttpMusicSource(HttpClient httpClient, ILogger logger)
    {
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected HttpClient HttpClient { get; }
    protected ILogger Logger { get; }

    public abstract string Key { get; }
    public abstract int Priority { get; }
    public abstract bool IsAdFree { get; }
    public abstract bool SupportsOffline { get; }
    public abstract SourceCapabilities Caps { get; }

    public abstract Task<IReadOnlyList<TrackCandidate>> SearchAsync(
        SearchQuery query,
        CancellationToken cancellationToken);

    public abstract Task<PlaybackHandle> ResolveStreamAsync(
        string sourceTrackId,
        CancellationToken cancellationToken);

    public abstract Task<TrackMetadata> GetMetadataAsync(
        string sourceTrackId,
        CancellationToken cancellationToken);

    protected async Task<HttpResponseMessage> SendLoggedAsync(
        HttpRequestMessage request,
        HttpCompletionOption completionOption,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var started = Stopwatch.StartNew();
        try
        {
            var response = await HttpClient
                .SendAsync(request, completionOption, cancellationToken)
                .ConfigureAwait(false);
            Logger.LogInformation(
                "Source {SourceKey} {Method} {Uri} completed in {ElapsedMs} ms with HTTP {StatusCode}",
                Key,
                request.Method.Method,
                request.RequestUri,
                started.ElapsedMilliseconds,
                (int)response.StatusCode);
            return response;
        }
        catch (Exception exception) when (exception is not OperationCanceledException and not OutOfMemoryException)
        {
            Logger.LogWarning(
                exception,
                "Source {SourceKey} {Method} {Uri} failed after {ElapsedMs} ms",
                Key,
                request.Method.Method,
                request.RequestUri,
                started.ElapsedMilliseconds);
            throw;
        }
    }

    protected void EnsureSuccessStatusCode(HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);

        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var status = (int)response.StatusCode;
        Logger.LogWarning(
            "Source {SourceKey} returned HTTP {StatusCode} for {Uri}",
            Key,
            status,
            response.RequestMessage?.RequestUri);

        throw new SourceUnavailableException(
            Key,
            status,
            $"Source '{Key}' is unavailable (HTTP {status} {FormatReason(response.StatusCode)}).");
    }

    protected async Task<T> ReadJsonAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(response);
        EnsureSuccessStatusCode(response);

        try
        {
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            var value = await JsonSerializer.DeserializeAsync<T>(stream, SerializerOptions, cancellationToken)
                .ConfigureAwait(false);
            if (value is null)
            {
                throw new SourceUnavailableException(Key, (int)response.StatusCode, $"Source '{Key}' returned empty JSON.");
            }

            return value;
        }
        catch (JsonException exception)
        {
            Logger.LogError(exception, "Failed to deserialize JSON from {SourceKey}", Key);
            throw new SourceUnavailableException(
                Key,
                (int)response.StatusCode,
                $"Source '{Key}' returned invalid JSON.",
                exception);
        }
    }

    private static string FormatReason(HttpStatusCode statusCode) =>
        statusCode.ToString();
}
