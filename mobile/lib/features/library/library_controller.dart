import 'dart:async';

import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/data/local/library_local_store.dart';
import 'package:sonora/data/repositories/library_client.dart';
import 'package:sonora/domain/models/playlist.dart';
import 'package:sonora/domain/models/track.dart';

class LibraryUiState {
  const LibraryUiState({
    this.liked = const [],
    this.playlists = const [],
    this.syncing = false,
    this.error,
  });

  final List<LikedLibraryItem> liked;
  final List<PlaylistSummary> playlists;
  final bool syncing;
  final String? error;

  Set<String> get likedIds => liked.map((item) => item.track.id).toSet();

  bool isLiked(String trackId) => likedIds.contains(trackId);

  LibraryUiState copyWith({
    List<LikedLibraryItem>? liked,
    List<PlaylistSummary>? playlists,
    bool? syncing,
    String? error,
    bool clearError = false,
  }) {
    return LibraryUiState(
      liked: liked ?? this.liked,
      playlists: playlists ?? this.playlists,
      syncing: syncing ?? this.syncing,
      error: clearError ? null : error ?? this.error,
    );
  }
}

class LibraryController extends StateNotifier<LibraryUiState> {
  LibraryController(this._client) : super(const LibraryUiState()) {
    _subs.add(_client.store.watchLiked().listen((liked) {
      state = state.copyWith(liked: liked);
    }));
    _subs.add(_client.store.watchPlaylists().listen((playlists) {
      state = state.copyWith(playlists: playlists);
    }));
  }

  final LibraryClient _client;
  final List<StreamSubscription<dynamic>> _subs = [];
  bool _syncing = false;

  Future<void> sync() async {
    if (_syncing) {
      return;
    }
    _syncing = true;
    state = state.copyWith(syncing: true, clearError: true);
    try {
      await _client.sync();
      state = state.copyWith(syncing: false);
    } on DioException catch (error) {
      state = state.copyWith(syncing: false, error: LibraryClient.unwrap(error).toString());
    } catch (error) {
      state = state.copyWith(syncing: false, error: '$error');
    } finally {
      _syncing = false;
    }
  }

  Future<void> toggleLike(Track track) async {
    final liked = state.isLiked(track.id);
    if (liked) {
      await _client.store.removeLiked(track.id);
      try {
        await _client.unlike(track.id);
      } catch (error) {
        await _client.store.upsertLiked(track, DateTime.now().toUtc());
        rethrow;
      }
    } else {
      await _client.store.upsertLiked(track, DateTime.now().toUtc());
      try {
        await _client.like(track);
      } catch (error) {
        await _client.store.removeLiked(track.id);
        rethrow;
      }
    }
  }

  Future<PlaylistDetail> createPlaylist(String name) => _client.createPlaylist(name);

  Future<void> addToPlaylist(String playlistId, Track track) =>
      _client.addToPlaylist(playlistId: playlistId, track: track);

  Future<void> deletePlaylist(String id) => _client.deletePlaylist(id);

  Future<void> clearLocal() => _client.store.clear();

  @override
  void dispose() {
    for (final sub in _subs) {
      sub.cancel();
    }
    super.dispose();
  }
}
