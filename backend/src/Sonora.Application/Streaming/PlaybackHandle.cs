using System.Text.Json.Serialization;

namespace Sonora.Application.Streaming;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(DirectStream), "direct")]
[JsonDerivedType(typeof(SpotifyUri), "spotify")]
[JsonDerivedType(typeof(YouTubeVideo), "youtube")]
[JsonDerivedType(typeof(LocalFile), "local")]
public abstract record PlaybackHandle
{
    private PlaybackHandle()
    {
    }

    public sealed record DirectStream(
        Uri Uri,
        string MimeType,
        int? Bitrate,
        DateTimeOffset? ExpiresAt) : PlaybackHandle;

    public sealed record SpotifyUri(string Uri) : PlaybackHandle;

    public sealed record YouTubeVideo(string Id, bool AdsExpected) : PlaybackHandle;

    public sealed record LocalFile(string Path) : PlaybackHandle;
}
