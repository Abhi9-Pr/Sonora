import 'package:audio_service/audio_service.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/data/api/sonora_api.dart';
import 'package:sonora/data/api/sonora_dio.dart';
import 'package:sonora/data/auth/secure_token_store.dart';
import 'package:sonora/data/auth/token_store.dart';
import 'package:sonora/data/local/library_local_store.dart';
import 'package:sonora/data/local/sonora_database.dart';
import 'package:sonora/data/repositories/library_client.dart';
import 'package:sonora/data/repositories/music_repository_impl.dart';
import 'package:sonora/domain/repositories/music_repository.dart';
import 'package:sonora/features/auth/auth_controller.dart';
import 'package:sonora/features/auth/auth_state.dart';
import 'package:sonora/features/library/library_controller.dart';
import 'package:sonora/features/library/playlist_detail_controller.dart';
import 'package:sonora/features/player/playback_controller.dart';
import 'package:sonora/features/player/sonora_audio_handler.dart';
import 'package:sonora/features/search/search_controller.dart';

final audioHandlerProvider = Provider<AudioHandler>((ref) {
  throw StateError('audioHandlerProvider must be overridden in main().');
});

final tokenStoreProvider = Provider<TokenStore>((ref) => SecureTokenStore());

final sonoraDatabaseProvider = Provider<SonoraDatabase>((ref) {
  final db = SonoraDatabase(SonoraDatabase.openConnection());
  ref.onDispose(db.close);
  return db;
});

final libraryStoreProvider = Provider<LibraryLocalStore>((ref) {
  return LibraryLocalStore(ref.watch(sonoraDatabaseProvider));
});

final authApiProvider = Provider<SonoraApi>((ref) => SonoraApi(createSonoraDio()));

final authControllerProvider = StateNotifierProvider<AuthController, AuthState>((ref) {
  return AuthController(ref.watch(tokenStoreProvider), ref.watch(authApiProvider));
});

final sonoraApiProvider = Provider<SonoraApi>((ref) {
  final store = ref.watch(tokenStoreProvider);
  return SonoraApi(
    createSonoraDio(
      tokenStore: store,
      refresh: () => ref.read(authControllerProvider.notifier).refreshSession(),
      onSessionExpired: () {
        ref.read(authControllerProvider.notifier).forceSignOut();
      },
    ),
  );
});

final libraryClientProvider = Provider<LibraryClient>((ref) {
  return LibraryClient(ref.watch(sonoraApiProvider), ref.watch(libraryStoreProvider));
});

final libraryControllerProvider =
    StateNotifierProvider<LibraryController, LibraryUiState>((ref) {
  return LibraryController(ref.watch(libraryClientProvider));
});

final playlistDetailControllerProvider =
    StateNotifierProvider.family<PlaylistDetailController, PlaylistDetailUiState, String>(
  (ref, playlistId) => PlaylistDetailController(ref.watch(libraryClientProvider), playlistId),
);

final musicRepositoryProvider = Provider<MusicRepository>((ref) {
  return MusicRepositoryImpl(ref.watch(sonoraApiProvider));
});

final playbackControllerProvider =
    StateNotifierProvider<PlaybackController, PlaybackUiState>((ref) {
  return PlaybackController(ref.watch(audioHandlerProvider));
});

final playbackFailuresProvider = StreamProvider<String>((ref) {
  final handler = ref.watch(audioHandlerProvider);
  if (handler is SonoraAudioHandler) {
    return handler.playbackFailures;
  }
  return const Stream.empty();
});

final searchControllerProvider =
    StateNotifierProvider<SearchController, SearchUiState>((ref) {
  return SearchController(ref.watch(musicRepositoryProvider));
});
