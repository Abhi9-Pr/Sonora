namespace Sonora.Sources.Abstractions;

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
