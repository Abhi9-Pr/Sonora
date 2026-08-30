import 'dart:convert';

import 'package:sonora/domain/models/track.dart';

class TrackCodec {
  static String artistsJson(List<String> artists) => jsonEncode(artists);

  static List<String> artists(String json) {
    final decoded = jsonDecode(json);
    if (decoded is! List) {
      return const [];
    }
    return decoded.map((item) => item.toString()).toList();
  }

  static String sourcesJson(List<TrackSource> sources) => jsonEncode(
        sources
            .map(
              (source) => {
                'key': source.key,
                'adFree': source.adFree,
                'bitrate': source.bitrate,
                'confidence': source.confidence,
              },
            )
            .toList(),
      );

  static List<TrackSource> sources(String json) {
    final decoded = jsonDecode(json);
    if (decoded is! List) {
      return const [];
    }
    return decoded.map((item) {
      final map = item as Map<String, dynamic>;
      return TrackSource(
        key: map['key'] as String,
        adFree: map['adFree'] as bool? ?? false,
        bitrate: map['bitrate'] as int?,
        confidence: (map['confidence'] as num?)?.toDouble() ?? 0,
      );
    }).toList();
  }

  static Track toTrack({
    required String id,
    required String title,
    required String artistsJson,
    required int? durationMs,
    required String? artworkUrl,
    required String sourcesJsonValue,
    required String bestSource,
  }) {
    return Track(
      id: id,
      title: title,
      artists: artists(artistsJson),
      duration: durationMs == null ? null : Duration(milliseconds: durationMs),
      artworkUrl: artworkUrl,
      sources: sources(sourcesJsonValue),
      bestSource: bestSource,
    );
  }
}
