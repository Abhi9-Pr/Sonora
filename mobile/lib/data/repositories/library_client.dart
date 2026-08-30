import 'package:dio/dio.dart';
import 'package:sonora/data/api/dto_mappers.dart';
import 'package:sonora/data/api/dtos/playlist_dtos.dart';
import 'package:sonora/data/api/sonora_api.dart';
import 'package:sonora/data/api/sonora_api_exception.dart';
import 'package:sonora/data/local/library_local_store.dart';
import 'package:sonora/domain/models/playlist.dart';
import 'package:sonora/domain/models/track.dart';

class LibraryClient {
  LibraryClient(this._api, this._store);

  final SonoraApi _api;
  final LibraryLocalStore _store;

  LibraryLocalStore get store => _store;

  Future<void> sync() async {
    final liked = <LikedLibraryItem>[];
    String? cursor;
    do {
      final page = await _api.listLibraryTracks(cursor: cursor, limit: 50);
      liked.addAll(page.items.map(DtoMappers.toLikedItem));
      cursor = page.nextCursor;
    } while (cursor != null);

    final summaries = (await _api.listPlaylists()).map(DtoMappers.toPlaylistSummary).toList();
    final details = <String, PlaylistDetail>{};
    for (final summary in summaries) {
      details[summary.id] = DtoMappers.toPlaylistDetail(await _api.getPlaylist(summary.id));
    }

    await _store.replaceLiked(liked);
    await _store.replacePlaylists(playlists: summaries, details: details);
  }

  Future<void> like(Track track) => _api.likeTrack(track.id);

  Future<void> unlike(String trackId) => _api.unlikeTrack(trackId);

  Future<PlaylistDetail> fetchPlaylist(String id) async {
    final detail = DtoMappers.toPlaylistDetail(await _api.getPlaylist(id));
    await _store.upsertPlaylist(detail);
    return detail;
  }

  Future<PlaylistDetail> createPlaylist(String name, {String? description}) async {
    final detail = DtoMappers.toPlaylistDetail(
      await _api.createPlaylist(CreatePlaylistRequest(name: name, description: description)),
    );
    await _store.upsertPlaylist(detail);
    return detail;
  }

  Future<PlaylistDetail> addToPlaylist({
    required String playlistId,
    required Track track,
  }) async {
    final detail = DtoMappers.toPlaylistDetail(
      await _api.addPlaylistItems(
        playlistId,
        PlaylistTrackIdsRequest(trackIds: [track.id]),
      ),
    );
    await _store.upsertPlaylist(detail);
    return detail;
  }

  Future<void> removePlaylistItems({required String playlistId, required List<String> trackIds}) async {
    await _api.removePlaylistItems(playlistId, PlaylistTrackIdsRequest(trackIds: trackIds));
    final detail = DtoMappers.toPlaylistDetail(await _api.getPlaylist(playlistId));
    await _store.upsertPlaylist(detail);
  }

  Future<PlaylistDetail> reorder({required String playlistId, required int from, required int to}) async {
    final detail = DtoMappers.toPlaylistDetail(
      await _api.reorderPlaylistItems(playlistId, ReorderPlaylistItemsRequest(from: from, to: to)),
    );
    await _store.upsertPlaylist(detail);
    return detail;
  }

  Future<void> deletePlaylist(String id) async {
    await _api.deletePlaylist(id);
    await _store.deletePlaylist(id);
  }

  static Object unwrap(DioException error) {
    final wrapped = error.error;
    if (wrapped is SonoraApiException) {
      return wrapped;
    }
    return SonoraApiException(
      error: 'network_error',
      message: error.message ?? 'Network request failed.',
      statusCode: error.response?.statusCode,
    );
  }
}
