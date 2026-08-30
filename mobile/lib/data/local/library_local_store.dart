import 'package:drift/drift.dart';
import 'package:sonora/data/local/sonora_database.dart';
import 'package:sonora/data/local/track_codec.dart';
import 'package:sonora/domain/models/playlist.dart';
import 'package:sonora/domain/models/track.dart';

class LikedLibraryItem {
  const LikedLibraryItem({required this.track, required this.addedAt});

  final Track track;
  final DateTime addedAt;
}

class LibraryLocalStore {
  LibraryLocalStore(this._db);

  final SonoraDatabase _db;

  Stream<List<LikedLibraryItem>> watchLiked() {
    return (_db.select(_db.likedTracks)..orderBy([(row) => OrderingTerm.desc(row.addedAt)])).watch().map(
          (rows) => rows
              .map(
                (row) => LikedLibraryItem(
                  track: TrackCodec.toTrack(
                    id: row.trackId,
                    title: row.title,
                    artistsJson: row.artistsJson,
                    durationMs: row.durationMs,
                    artworkUrl: row.artworkUrl,
                    sourcesJsonValue: row.sourcesJson,
                    bestSource: row.bestSource,
                  ),
                  addedAt: row.addedAt,
                ),
              )
              .toList(),
        );
  }

  Stream<List<PlaylistSummary>> watchPlaylists() {
    return (_db.select(_db.cachedPlaylists)..orderBy([(row) => OrderingTerm.desc(row.updatedAt)])).watch().map(
          (rows) => rows
              .map(
                (row) => PlaylistSummary(
                  id: row.id,
                  name: row.name,
                  description: row.description,
                  itemCount: row.itemCount,
                  createdAt: row.createdAt,
                  updatedAt: row.updatedAt,
                ),
              )
              .toList(),
        );
  }

  Stream<PlaylistDetail?> watchPlaylist(String id) {
    return _db.select(_db.cachedPlaylists).watch().asyncMap((_) => getPlaylist(id));
  }

  Future<PlaylistDetail?> getPlaylist(String id) async {
    final header = await (_db.select(_db.cachedPlaylists)..where((row) => row.id.equals(id))).getSingleOrNull();
    if (header == null) {
      return null;
    }
    final rows = await (_db.select(_db.cachedPlaylistItems)
          ..where((row) => row.playlistId.equals(id))
          ..orderBy([(row) => OrderingTerm.asc(row.position)]))
        .get();
    return PlaylistDetail(
      id: header.id,
      name: header.name,
      description: header.description,
      createdAt: header.createdAt,
      updatedAt: header.updatedAt,
      items: rows
          .map(
            (row) => PlaylistEntry(
              position: row.position,
              addedAt: row.addedAt,
              track: TrackCodec.toTrack(
                id: row.trackId,
                title: row.title,
                artistsJson: row.artistsJson,
                durationMs: row.durationMs,
                artworkUrl: row.artworkUrl,
                sourcesJsonValue: row.sourcesJson,
                bestSource: row.bestSource,
              ),
            ),
          )
          .toList(),
    );
  }

  Future<void> replaceLiked(List<LikedLibraryItem> items) async {
    await _db.transaction(() async {
      await _db.delete(_db.likedTracks).go();
      for (final item in items) {
        await upsertLiked(item.track, item.addedAt);
      }
    });
  }

  Future<void> upsertLiked(Track track, DateTime addedAt) {
    return _db.into(_db.likedTracks).insertOnConflictUpdate(
          LikedTracksCompanion.insert(
            trackId: track.id,
            title: track.title,
            artistsJson: TrackCodec.artistsJson(track.artists),
            durationMs: Value(track.duration?.inMilliseconds),
            artworkUrl: Value(track.artworkUrl),
            sourcesJson: TrackCodec.sourcesJson(track.sources),
            bestSource: track.bestSource,
            addedAt: addedAt,
          ),
        );
  }

  Future<void> removeLiked(String trackId) {
    return (_db.delete(_db.likedTracks)..where((row) => row.trackId.equals(trackId))).go();
  }

  Future<void> replacePlaylists({
    required List<PlaylistSummary> playlists,
    required Map<String, PlaylistDetail> details,
  }) async {
    await _db.transaction(() async {
      await _db.delete(_db.cachedPlaylistItems).go();
      await _db.delete(_db.cachedPlaylists).go();
      for (final playlist in playlists) {
        final detail = details[playlist.id];
        await _upsertPlaylist(detail ?? PlaylistDetail.fromSummary(playlist, const []));
      }
    });
  }

  Future<void> upsertPlaylist(PlaylistDetail playlist) => _upsertPlaylist(playlist);

  Future<void> _upsertPlaylist(PlaylistDetail playlist) async {
    await _db.into(_db.cachedPlaylists).insertOnConflictUpdate(
          CachedPlaylistsCompanion.insert(
            id: playlist.id,
            name: playlist.name,
            description: Value(playlist.description),
            itemCount: playlist.items.length,
            createdAt: playlist.createdAt,
            updatedAt: playlist.updatedAt,
          ),
        );
    await (_db.delete(_db.cachedPlaylistItems)..where((row) => row.playlistId.equals(playlist.id))).go();
    for (final item in playlist.items) {
      await _db.into(_db.cachedPlaylistItems).insert(
            CachedPlaylistItemsCompanion.insert(
              playlistId: playlist.id,
              trackId: item.track.id,
              position: item.position,
              addedAt: item.addedAt,
              title: item.track.title,
              artistsJson: TrackCodec.artistsJson(item.track.artists),
              durationMs: Value(item.track.duration?.inMilliseconds),
              artworkUrl: Value(item.track.artworkUrl),
              sourcesJson: TrackCodec.sourcesJson(item.track.sources),
              bestSource: item.track.bestSource,
            ),
          );
    }
  }

  Future<void> deletePlaylist(String id) async {
    await (_db.delete(_db.cachedPlaylistItems)..where((row) => row.playlistId.equals(id))).go();
    await (_db.delete(_db.cachedPlaylists)..where((row) => row.id.equals(id))).go();
  }

  Future<void> clear() async {
    await _db.transaction(() async {
      await _db.delete(_db.cachedPlaylistItems).go();
      await _db.delete(_db.cachedPlaylists).go();
      await _db.delete(_db.likedTracks).go();
    });
  }
}
