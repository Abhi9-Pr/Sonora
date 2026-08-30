using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Sonora.Application.Streaming;
using Sonora.Sources.Abstractions;
using Sonora.Sources.Audius;
using Sonora.Sources.Exceptions;
using Xunit;

namespace Sonora.Sources.Tests;

public sealed class AudiusMusicSourceTests
{
    [Fact]
    public async Task SearchAsync_maps_successful_results()
    {
        using var source = CreateSource(
            new ScriptedHandler()
                .On(uri => uri.Host == "api.audius.co", Fixture("discovery-single.json"))
                .On(uri => uri.AbsolutePath == "/v1/tracks/search", Fixture("search-success.json")));

        var results = await source.Source.SearchAsync(
            new SearchQuery("night", ["track"], 10, null),
            CancellationToken.None);

        var track = Assert.Single(results);
        Assert.Equal("audius", track.SourceKey);
        Assert.Equal("D7KyD", track.SourceTrackId);
        Assert.Equal("Night Ride", track.Title);
        Assert.Equal(["Some Artist"], track.ArtistNames);
        Assert.Equal(210_000, track.DurationMs);
        Assert.Equal("https://cdn.example/1000.jpg", track.ArtworkUrl);
        Assert.Equal("USRC17607839", track.Isrc);
        Assert.Equal(320, track.Bitrate);
        Assert.True(track.IsAdFree);
        Assert.Equal(1500, track.RawPopularity);
        Assert.Contains(source.Handler.Requests, uri => uri.Query.Contains("app_name=Sonora", StringComparison.Ordinal));
    }

    [Fact]
    public async Task SearchAsync_returns_empty_when_api_has_no_matches()
    {
        using var source = CreateSource(
            new ScriptedHandler()
                .On(uri => uri.Host == "api.audius.co", Fixture("discovery-single.json"))
                .On(uri => uri.AbsolutePath == "/v1/tracks/search", Fixture("search-empty.json")));

        var results = await source.Source.SearchAsync(
            new SearchQuery("zzzz", ["track"], 10, null),
            CancellationToken.None);

        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_fails_over_to_another_discovery_node()
    {
        using var source = CreateSource(
            new ScriptedHandler()
                .On(uri => uri.Host == "api.audius.co", Fixture("discovery.json"))
                .On(uri => uri.Host == "node-a.test" && uri.AbsolutePath == "/v1/tracks/search", HttpStatusCode.InternalServerError, "fail")
                .On(uri => uri.Host == "node-b.test" && uri.AbsolutePath == "/v1/tracks/search", Fixture("search-success.json")));

        var results = await source.Source.SearchAsync(
            new SearchQuery("night", ["track"], 10, null),
            CancellationToken.None);

        Assert.Single(results);
        Assert.Contains(source.Handler.Requests, uri => uri.Host == "node-a.test");
        Assert.Contains(source.Handler.Requests, uri => uri.Host == "node-b.test");
    }

    [Fact]
    public async Task SearchAsync_throws_on_malformed_json()
    {
        using var source = CreateSource(
            new ScriptedHandler()
                .On(uri => uri.Host == "api.audius.co", Fixture("discovery-single.json"))
                .On(uri => uri.AbsolutePath == "/v1/tracks/search", Fixture("malformed.json")));

        await Assert.ThrowsAsync<SourceUnavailableException>(() =>
            source.Source.SearchAsync(new SearchQuery("night", ["track"], 10, null), CancellationToken.None));
    }

    [Fact]
    public async Task SearchAsync_throws_on_500()
    {
        using var source = CreateSource(
            new ScriptedHandler()
                .On(uri => uri.Host == "api.audius.co", Fixture("discovery-single.json"))
                .On(uri => uri.AbsolutePath == "/v1/tracks/search", HttpStatusCode.InternalServerError, "error"));

        var exception = await Assert.ThrowsAsync<SourceUnavailableException>(() =>
            source.Source.SearchAsync(new SearchQuery("night", ["track"], 10, null), CancellationToken.None));

        Assert.Equal(500, exception.StatusCode);
    }

    [Fact]
    public async Task ResolveStreamAsync_returns_direct_stream_url_without_downloading()
    {
        using var source = CreateSource(
            new ScriptedHandler()
                .On(uri => uri.Host == "api.audius.co", Fixture("discovery-single.json")));

        var handle = await source.Source.ResolveStreamAsync("D7KyD", CancellationToken.None);

        var stream = Assert.IsType<PlaybackHandle.DirectStream>(handle);
        Assert.Equal("audio/mpeg", stream.MimeType);
        Assert.Contains("/v1/tracks/D7KyD/stream", stream.Uri.AbsolutePath, StringComparison.Ordinal);
        Assert.Contains("app_name=Sonora", stream.Uri.Query, StringComparison.Ordinal);
        Assert.DoesNotContain(source.Handler.Requests, uri => uri.AbsolutePath.Contains("/stream", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetMetadataAsync_maps_downloadable_to_offline_allowed()
    {
        using var source = CreateSource(
            new ScriptedHandler()
                .On(uri => uri.Host == "api.audius.co", Fixture("discovery-single.json"))
                .On(uri => uri.AbsolutePath == "/v1/tracks/D7KyD", Fixture("track.json")));

        var metadata = await source.Source.GetMetadataAsync("D7KyD", CancellationToken.None);

        Assert.True(metadata.OfflineAllowed);
        Assert.Equal("Night Drives", metadata.AlbumName);
        Assert.Equal(2019, metadata.ReleaseYear);
        Assert.Equal(210_000, metadata.DurationMs);
    }

    private static string Fixture(string name) =>
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "audius", name));

    private static SourceHandle CreateSource(ScriptedHandler handler)
    {
        var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(5) };
        var options = Options.Create(new AudiusOptions
        {
            Enabled = true,
            AppName = "Sonora",
            DiscoveryUrl = "https://api.audius.co"
        });
        var source = new AudiusMusicSource(
            http,
            options,
            new PreferFirstSelector(),
            TimeProvider.System,
            NullLogger<AudiusMusicSource>.Instance);
        return new SourceHandle(source, http, handler);
    }

    private sealed class PreferFirstSelector : IAudiusNodeSelector
    {
        public Uri Select(IReadOnlyList<Uri> nodes, Uri? exclude)
        {
            return nodes.FirstOrDefault(node => exclude is null || !string.Equals(node.Host, exclude.Host, StringComparison.OrdinalIgnoreCase))
                   ?? nodes[0];
        }
    }

    private sealed class SourceHandle : IDisposable
    {
        public SourceHandle(AudiusMusicSource source, HttpClient httpClient, ScriptedHandler handler)
        {
            Source = source;
            HttpClient = httpClient;
            Handler = handler;
        }

        public AudiusMusicSource Source { get; }
        public HttpClient HttpClient { get; }
        public ScriptedHandler Handler { get; }

        public void Dispose() => HttpClient.Dispose();
    }

    private sealed class ScriptedHandler : HttpMessageHandler
    {
        private readonly List<(Func<Uri, bool> Match, HttpStatusCode Status, string Body)> _rules = [];

        public List<Uri> Requests { get; } = [];

        public ScriptedHandler On(Func<Uri, bool> match, string json) =>
            On(match, HttpStatusCode.OK, json);

        public ScriptedHandler On(Func<Uri, bool> match, HttpStatusCode status, string body)
        {
            _rules.Add((match, status, body));
            return this;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var uri = request.RequestUri ?? throw new InvalidOperationException("Request URI is required.");
            Requests.Add(uri);
            var rule = _rules.FirstOrDefault(candidate => candidate.Match(uri));
            if (rule.Match is null)
            {
                throw new InvalidOperationException($"No stub for {uri}");
            }

            var response = new HttpResponseMessage(rule.Status)
            {
                RequestMessage = request,
                Content = new StringContent(rule.Body, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }
}
