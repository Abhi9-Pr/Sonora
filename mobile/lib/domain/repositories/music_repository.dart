import 'package:sonora/domain/models/playback_handle.dart';
import 'package:sonora/domain/models/search_page.dart';

abstract class MusicRepository {
  Future<SearchPage> search({
    required String q,
    bool adFreeOnly = true,
    int limit = 25,
  });

  Future<PlaybackHandle> resolveStream({
    required String trackId,
    bool adFreeOnly = true,
  });
}
