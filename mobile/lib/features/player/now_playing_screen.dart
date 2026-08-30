import 'package:audio_service/audio_service.dart';
import 'package:cached_network_image/cached_network_image.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:palette_generator/palette_generator.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/data/api/api_error_mapper.dart';
import 'package:sonora/domain/models/track.dart';
import 'package:sonora/shared/format.dart';
import 'package:sonora/shared/haptics.dart';
import 'package:sonora/shared/widgets/artwork_image.dart';
import 'package:sonora/shared/widgets/feedback_states.dart';

class NowPlayingScreen extends ConsumerStatefulWidget {
  const NowPlayingScreen({super.key});

  @override
  ConsumerState<NowPlayingScreen> createState() => _NowPlayingScreenState();
}

class _NowPlayingScreenState extends ConsumerState<NowPlayingScreen> {
  Color _start = const Color(0xFF0A0A0A);
  Color _end = const Color(0xFF000000);
  String? _paletteKey;

  @override
  Widget build(BuildContext context) {
    final playback = ref.watch(playbackControllerProvider);
    final controller = ref.read(playbackControllerProvider.notifier);
    final current = playback.current;
    final duration = playback.duration ?? Duration.zero;
    final position = playback.position > duration && duration > Duration.zero
        ? duration
        : playback.position;

    _schedulePalette(current);

    if (current == null) {
      return Scaffold(
        appBar: AppBar(title: const Text('Now Playing')),
        body: const EmptyState(
          icon: Icons.play_circle_outline,
          title: 'Nothing playing',
          message: 'Pick a track from search or your library.',
        ),
      );
    }

    final artTag = current.extras?['trackId'] as String? ?? current.id;
    final scheme = Theme.of(context).colorScheme;

    return Scaffold(
      body: AnimatedContainer(
        duration: const Duration(milliseconds: 400),
        decoration: BoxDecoration(
          gradient: LinearGradient(
            begin: Alignment.topCenter,
            end: Alignment.bottomCenter,
            colors: [_start, _end, scheme.surface],
            stops: const [0, 0.45, 1],
          ),
        ),
        child: SafeArea(
          child: Padding(
            padding: const EdgeInsets.all(24),
            child: Column(
              children: [
                Align(
                  alignment: Alignment.centerLeft,
                  child: IconButton(
                    onPressed: () => Navigator.of(context).maybePop(),
                    icon: const Icon(Icons.keyboard_arrow_down),
                  ),
                ),
                Expanded(
                  child: Center(
                    child: AspectRatio(
                      aspectRatio: 1,
                      child: ArtworkImage(
                        url: current.artUri?.toString(),
                        heroTag: 'artwork-$artTag',
                        borderRadius: 16,
                        iconSize: 96,
                      ),
                    ),
                  ),
                ),
                const SizedBox(height: 24),
                Text(
                  current.title,
                  style: Theme.of(context).textTheme.headlineSmall,
                  textAlign: TextAlign.center,
                ),
                const SizedBox(height: 8),
                Text(
                  current.artist ?? '',
                  style: Theme.of(context).textTheme.bodyLarge,
                  textAlign: TextAlign.center,
                ),
                const SizedBox(height: 24),
                Slider(
                  max: duration.inMilliseconds <= 0 ? 1 : duration.inMilliseconds.toDouble(),
                  value: duration.inMilliseconds <= 0
                      ? 0
                      : position.inMilliseconds.clamp(0, duration.inMilliseconds).toDouble(),
                  onChanged: duration.inMilliseconds <= 0
                      ? null
                      : (value) => controller.seek(Duration(milliseconds: value.round())),
                ),
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Text(formatDuration(position)),
                    Text(formatDuration(playback.duration)),
                  ],
                ),
                const SizedBox(height: 8),
                LikeButton(track: _trackFromMedia(current)),
                const SizedBox(height: 8),
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceEvenly,
                  children: [
                    IconButton(
                      onPressed: () {
                        Haptics.selection();
                        controller.toggleShuffle();
                      },
                      icon: Icon(
                        Icons.shuffle,
                        color: playback.shuffleMode == AudioServiceShuffleMode.none
                            ? null
                            : Theme.of(context).colorScheme.primary,
                      ),
                    ),
                    IconButton(
                      onPressed: () {
                        Haptics.tap();
                        controller.skipToPrevious();
                      },
                      icon: const Icon(Icons.skip_previous),
                      iconSize: 36,
                    ),
                    IconButton.filled(
                      onPressed: () {
                        Haptics.tap();
                        controller.togglePlayPause();
                      },
                      icon: Icon(playback.playing ? Icons.pause : Icons.play_arrow),
                      iconSize: 36,
                    ),
                    IconButton(
                      onPressed: () {
                        Haptics.tap();
                        controller.skipToNext();
                      },
                      icon: const Icon(Icons.skip_next),
                      iconSize: 36,
                    ),
                    IconButton(
                      onPressed: () {
                        Haptics.selection();
                        controller.cycleRepeat();
                      },
                      icon: Icon(
                        playback.repeatMode == AudioServiceRepeatMode.one
                            ? Icons.repeat_one
                            : Icons.repeat,
                        color: playback.repeatMode == AudioServiceRepeatMode.none
                            ? null
                            : Theme.of(context).colorScheme.primary,
                      ),
                    ),
                  ],
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }

  void _schedulePalette(MediaItem? current) {
    final key = current?.artUri?.toString();
    if (key == _paletteKey) {
      return;
    }
    _paletteKey = key;
    if (key == null) {
      WidgetsBinding.instance.addPostFrameCallback((_) {
        if (mounted) {
          setState(() {
            _start = const Color(0xFF1A1A1A);
            _end = const Color(0xFF000000);
          });
        }
      });
      return;
    }
    PaletteGenerator.fromImageProvider(
      CachedNetworkImageProvider(key),
      size: const Size(80, 80),
    ).then((palette) {
      if (!mounted || _paletteKey != key) {
        return;
      }
      setState(() {
        _start = palette.dominantColor?.color ?? palette.vibrantColor?.color ?? _start;
        _end = palette.darkMutedColor?.color ?? palette.darkVibrantColor?.color ?? _end;
      });
    }).catchError((_) {});
  }
}

Track _trackFromMedia(MediaItem item) {
  final extras = item.extras ?? const <String, dynamic>{};
  return Track(
    id: extras['trackId'] as String? ?? item.id,
    title: item.title,
    artists: item.artist == null || item.artist!.isEmpty ? const [] : item.artist!.split(', '),
    duration: item.duration,
    artworkUrl: item.artUri?.toString(),
    sources: const [],
    bestSource: '',
  );
}

class LikeButton extends ConsumerWidget {
  const LikeButton({super.key, required this.track});

  final Track track;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final liked = ref.watch(libraryControllerProvider.select((state) => state.isLiked(track.id)));
    return IconButton(
      tooltip: liked ? 'Unlike' : 'Like',
      onPressed: () async {
        try {
          await ref.read(libraryControllerProvider.notifier).toggleLike(track);
        } catch (error) {
          if (context.mounted) {
            ScaffoldMessenger.of(context).showSnackBar(
              SnackBar(content: Text(ApiErrorMapper.message(error))),
            );
          }
        }
      },
      icon: Icon(
        liked ? Icons.favorite : Icons.favorite_border,
        color: liked ? Theme.of(context).colorScheme.primary : null,
      ),
      iconSize: 32,
    );
  }
}
