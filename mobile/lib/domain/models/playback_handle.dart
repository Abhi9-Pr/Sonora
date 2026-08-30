sealed class PlaybackHandle {
  const PlaybackHandle();
}

final class DirectStream extends PlaybackHandle {
  const DirectStream({
    required this.uri,
    required this.mimeType,
    this.bitrate,
    this.expiresAt,
  });

  final Uri uri;
  final String mimeType;
  final int? bitrate;
  final DateTime? expiresAt;
}

final class SpotifyUri extends PlaybackHandle {
  const SpotifyUri({required this.uri});

  final String uri;
}

final class YouTubeVideo extends PlaybackHandle {
  const YouTubeVideo({required this.id, required this.adsExpected});

  final String id;
  final bool adsExpected;
}

final class LocalFile extends PlaybackHandle {
  const LocalFile({required this.path});

  final String path;
}
