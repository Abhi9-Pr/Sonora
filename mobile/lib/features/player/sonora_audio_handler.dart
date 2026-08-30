import 'dart:async';

import 'package:audio_service/audio_service.dart';
import 'package:just_audio/just_audio.dart';
import 'package:sonora/domain/models/playback_handle.dart';
import 'package:sonora/domain/models/track.dart';

// just_audio 0.10 prefers setAudioSources; the prompt requires ConcatenatingAudioSource.
// ignore_for_file: deprecated_member_use

/// Background playback uses [audio_service] + [just_audio].
/// Do not call `JustAudioBackground.init()` — it would fight `AudioService.init()`.
class SonoraAudioHandler extends BaseAudioHandler
    with QueueHandler, SeekHandler {
  SonoraAudioHandler() {
    _player.playbackEventStream.map(_transformEvent).pipe(playbackState);
    _player.sequenceStateStream.listen(_onSequenceState);
    _player.playbackEventStream.listen(
      (_) {},
      onError: (Object error, StackTrace stackTrace) {
        unawaited(_skipAfterFailure());
      },
    );
  }

  Stream<Duration> get positionStream => _player.positionStream;

  Stream<String> get playbackFailures => _failures.stream;

  final StreamController<String> _failures = StreamController<String>.broadcast();
  final AudioPlayer _player = AudioPlayer();
  final ConcatenatingAudioSource _playlist = ConcatenatingAudioSource(
    children: [],
  );
  bool _recovering = false;

  Future<void> playDirect(Track track, DirectStream stream) async {
    final item = MediaItem(
      id: stream.uri.toString(),
      title: track.title,
      artist: track.artistLine,
      artUri: track.artworkUrl == null ? null : Uri.parse(track.artworkUrl!),
      duration: track.duration,
      extras: {'trackId': track.id, 'mimeType': stream.mimeType},
    );
    try {
      await _playlist.clear();
      await _playlist.add(AudioSource.uri(stream.uri, tag: item));
      queue.add([item]);
      mediaItem.add(item);
      await _player.setAudioSource(_playlist);
      await play();
    } catch (_) {
      await _skipAfterFailure();
    }
  }

  Future<void> _skipAfterFailure() async {
    if (_recovering) {
      return;
    }
    _recovering = true;
    try {
      if (!_failures.isClosed) {
        _failures.add('Couldn’t play this track. Skipping.');
      }
      if (_player.hasNext) {
        await skipToNext();
      } else {
        await stop();
      }
    } catch (_) {
      try {
        await stop();
      } catch (_) {}
    } finally {
      _recovering = false;
    }
  }

  @override
  Future<void> play() => _player.play();

  @override
  Future<void> pause() => _player.pause();

  @override
  Future<void> stop() async {
    await _player.stop();
    await super.stop();
  }

  @override
  Future<void> seek(Duration position) => _player.seek(position);

  @override
  Future<void> skipToNext() => _player.seekToNext();

  @override
  Future<void> skipToPrevious() => _player.seekToPrevious();

  @override
  Future<void> setShuffleMode(AudioServiceShuffleMode shuffleMode) async {
    final enabled = shuffleMode != AudioServiceShuffleMode.none;
    await _player.setShuffleModeEnabled(enabled);
  }

  @override
  Future<void> setRepeatMode(AudioServiceRepeatMode repeatMode) async {
    final loopMode = switch (repeatMode) {
      AudioServiceRepeatMode.none => LoopMode.off,
      AudioServiceRepeatMode.one => LoopMode.one,
      AudioServiceRepeatMode.all || AudioServiceRepeatMode.group => LoopMode.all,
    };
    await _player.setLoopMode(loopMode);
  }

  void _onSequenceState(SequenceState sequenceState) {
    final items = sequenceState.sequence
        .map((source) => source.tag)
        .whereType<MediaItem>()
        .toList();
    queue.add(items);
    final index = sequenceState.currentIndex;
    if (index != null && index < items.length) {
      mediaItem.add(items[index]);
    }
  }

  PlaybackState _transformEvent(PlaybackEvent event) {
    return PlaybackState(
      controls: [
        MediaControl.skipToPrevious,
        if (_player.playing) MediaControl.pause else MediaControl.play,
        MediaControl.skipToNext,
        MediaControl.stop,
      ],
      systemActions: const {
        MediaAction.seek,
        MediaAction.seekForward,
        MediaAction.seekBackward,
        MediaAction.setShuffleMode,
        MediaAction.setRepeatMode,
      },
      androidCompactActionIndices: const [0, 1, 2],
      processingState: const {
        ProcessingState.idle: AudioProcessingState.idle,
        ProcessingState.loading: AudioProcessingState.loading,
        ProcessingState.buffering: AudioProcessingState.buffering,
        ProcessingState.ready: AudioProcessingState.ready,
        ProcessingState.completed: AudioProcessingState.completed,
      }[_player.processingState]!,
      playing: _player.playing,
      updatePosition: _player.position,
      bufferedPosition: _player.bufferedPosition,
      speed: _player.speed,
      queueIndex: event.currentIndex,
      shuffleMode: _player.shuffleModeEnabled
          ? AudioServiceShuffleMode.all
          : AudioServiceShuffleMode.none,
      repeatMode: switch (_player.loopMode) {
        LoopMode.off => AudioServiceRepeatMode.none,
        LoopMode.one => AudioServiceRepeatMode.one,
        LoopMode.all => AudioServiceRepeatMode.all,
      },
    );
  }
}
