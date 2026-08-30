class TrackSource {
  const TrackSource({
    required this.key,
    required this.adFree,
    this.bitrate,
    required this.confidence,
  });

  final String key;
  final bool adFree;
  final int? bitrate;
  final double confidence;
}

class Track {
  const Track({
    required this.id,
    required this.title,
    required this.artists,
    this.duration,
    this.artworkUrl,
    required this.sources,
    required this.bestSource,
  });

  final String id;
  final String title;
  final List<String> artists;
  final Duration? duration;
  final String? artworkUrl;
  final List<TrackSource> sources;
  final String bestSource;

  String get artistLine => artists.join(', ');
}
