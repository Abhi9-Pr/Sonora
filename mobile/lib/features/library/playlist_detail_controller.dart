import 'dart:async';

import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/data/repositories/library_client.dart';
import 'package:sonora/domain/models/playlist.dart';

class PlaylistDetailUiState {
  const PlaylistDetailUiState({
    this.playlist,
    this.loading = true,
    this.error,
  });

  final PlaylistDetail? playlist;
  final bool loading;
  final String? error;

  PlaylistDetailUiState copyWith({
    PlaylistDetail? playlist,
    bool? loading,
    String? error,
    bool clearError = false,
  }) {
    return PlaylistDetailUiState(
      playlist: playlist ?? this.playlist,
      loading: loading ?? this.loading,
      error: clearError ? null : error ?? this.error,
    );
  }
}

class PlaylistDetailController extends StateNotifier<PlaylistDetailUiState> {
  PlaylistDetailController(this._client, this.playlistId) : super(const PlaylistDetailUiState()) {
    _sub = _client.store.watchPlaylist(playlistId).listen((playlist) {
      if (playlist != null) {
        state = state.copyWith(playlist: playlist, loading: false);
      }
    });
    unawaited(refresh());
  }

  final LibraryClient _client;
  final String playlistId;
  StreamSubscription<PlaylistDetail?>? _sub;

  Future<void> refresh() async {
    try {
      final cached = await _client.store.getPlaylist(playlistId);
      if (cached != null) {
        state = state.copyWith(playlist: cached, loading: false);
      }
      await _client.fetchPlaylist(playlistId);
      final latest = await _client.store.getPlaylist(playlistId);
      state = state.copyWith(playlist: latest, loading: false, clearError: true);
    } on DioException catch (error) {
      state = state.copyWith(loading: false, error: LibraryClient.unwrap(error).toString());
    } catch (error) {
      state = state.copyWith(loading: false, error: '$error');
    }
  }

  Future<void> reorder(int from, int to) async {
    final current = state.playlist;
    if (current == null || from == to) {
      return;
    }
    final items = [...current.items];
    final moved = items.removeAt(from);
    items.insert(to, moved);
    final optimistic = PlaylistDetail(
      id: current.id,
      name: current.name,
      description: current.description,
      createdAt: current.createdAt,
      updatedAt: current.updatedAt,
      items: [
        for (var i = 0; i < items.length; i++)
          PlaylistEntry(position: i, addedAt: items[i].addedAt, track: items[i].track),
      ],
    );
    await _client.store.upsertPlaylist(optimistic);
    try {
      await _client.reorder(playlistId: playlistId, from: from, to: to);
    } catch (_) {
      await _client.store.upsertPlaylist(current);
      rethrow;
    }
  }

  Future<void> removeTrack(String trackId) async {
    final current = state.playlist;
    if (current == null) {
      return;
    }
    final optimistic = PlaylistDetail(
      id: current.id,
      name: current.name,
      description: current.description,
      createdAt: current.createdAt,
      updatedAt: current.updatedAt,
      items: [
        for (var i = 0; i < current.items.length; i++)
          if (current.items[i].track.id != trackId)
            PlaylistEntry(
              position: i,
              addedAt: current.items[i].addedAt,
              track: current.items[i].track,
            ),
      ],
    );
    final compacted = PlaylistDetail(
      id: optimistic.id,
      name: optimistic.name,
      description: optimistic.description,
      createdAt: optimistic.createdAt,
      updatedAt: optimistic.updatedAt,
      items: [
        for (var i = 0; i < optimistic.items.length; i++)
          PlaylistEntry(
            position: i,
            addedAt: optimistic.items[i].addedAt,
            track: optimistic.items[i].track,
          ),
      ],
    );
    await _client.store.upsertPlaylist(compacted);
    try {
      await _client.removePlaylistItems(playlistId: playlistId, trackIds: [trackId]);
    } catch (_) {
      await _client.store.upsertPlaylist(current);
      rethrow;
    }
  }

  @override
  void dispose() {
    _sub?.cancel();
    super.dispose();
  }
}
