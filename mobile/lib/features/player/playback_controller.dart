import 'dart:async';

import 'package:audio_service/audio_service.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/domain/models/playback_handle.dart';
import 'package:sonora/domain/models/track.dart';
import 'package:sonora/features/player/sonora_audio_handler.dart';

class PlaybackUiState {
  const PlaybackUiState({
    required this.playing,
    required this.position,
    this.duration,
    required this.queue,
    this.current,
    this.shuffleMode = AudioServiceShuffleMode.none,
    this.repeatMode = AudioServiceRepeatMode.none,
  });

  final bool playing;
  final Duration position;
  final Duration? duration;
  final List<MediaItem> queue;
  final MediaItem? current;
  final AudioServiceShuffleMode shuffleMode;
  final AudioServiceRepeatMode repeatMode;

  bool get hasTrack => current != null;

  PlaybackUiState copyWith({
    bool? playing,
    Duration? position,
    Duration? duration,
    List<MediaItem>? queue,
    MediaItem? current,
    AudioServiceShuffleMode? shuffleMode,
    AudioServiceRepeatMode? repeatMode,
  }) {
    return PlaybackUiState(
      playing: playing ?? this.playing,
      position: position ?? this.position,
      duration: duration ?? this.duration,
      queue: queue ?? this.queue,
      current: current ?? this.current,
      shuffleMode: shuffleMode ?? this.shuffleMode,
      repeatMode: repeatMode ?? this.repeatMode,
    );
  }
}

class PlaybackController extends StateNotifier<PlaybackUiState> {
  PlaybackController(this._handler)
      : super(
          const PlaybackUiState(
            playing: false,
            position: Duration.zero,
            queue: [],
          ),
        ) {
    _subs.add(_handler.playbackState.listen(_onPlaybackState));
    _subs.add(_handler.mediaItem.listen(_onMediaItem));
    _subs.add(_handler.queue.listen(_onQueue));
    _subs.add(_positionStream(_handler).listen(_onPosition));
  }

  final AudioHandler _handler;
  final List<StreamSubscription<dynamic>> _subs = [];

  static Stream<Duration> _positionStream(AudioHandler handler) {
    if (handler is SonoraAudioHandler) {
      return handler.positionStream;
    }
    return handler.playbackState.map((state) => state.updatePosition);
  }

  void _onPlaybackState(PlaybackState playback) {
    state = state.copyWith(
      playing: playback.playing,
      shuffleMode: playback.shuffleMode,
      repeatMode: playback.repeatMode,
    );
  }

  void _onMediaItem(MediaItem? item) {
    state = PlaybackUiState(
      playing: state.playing,
      position: state.position,
      duration: item?.duration,
      queue: state.queue,
      current: item,
      shuffleMode: state.shuffleMode,
      repeatMode: state.repeatMode,
    );
  }

  void _onQueue(List<MediaItem> queue) {
    state = state.copyWith(queue: queue);
  }

  void _onPosition(Duration position) {
    state = state.copyWith(position: position);
  }

  Future<void> play() => _handler.play();

  Future<void> pause() => _handler.pause();

  Future<void> seek(Duration position) => _handler.seek(position);

  Future<void> skipToNext() => _handler.skipToNext();

  Future<void> skipToPrevious() => _handler.skipToPrevious();

  Future<void> togglePlayPause() => state.playing ? pause() : play();

  Future<void> toggleShuffle() {
    final next = state.shuffleMode == AudioServiceShuffleMode.none
        ? AudioServiceShuffleMode.all
        : AudioServiceShuffleMode.none;
    return _handler.setShuffleMode(next);
  }

  Future<void> cycleRepeat() {
    final next = switch (state.repeatMode) {
      AudioServiceRepeatMode.none => AudioServiceRepeatMode.all,
      AudioServiceRepeatMode.all => AudioServiceRepeatMode.one,
      AudioServiceRepeatMode.one || AudioServiceRepeatMode.group =>
        AudioServiceRepeatMode.none,
    };
    return _handler.setRepeatMode(next);
  }

  Future<void> playDirect(Track track, DirectStream stream) async {
    final handler = _handler;
    if (handler is! SonoraAudioHandler) {
      throw StateError('Audio handler cannot enqueue tracks.');
    }
    await handler.playDirect(track, stream);
  }

  @override
  void dispose() {
    for (final sub in _subs) {
      sub.cancel();
    }
    super.dispose();
  }
}
