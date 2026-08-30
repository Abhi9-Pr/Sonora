import 'package:audio_service/audio_service.dart';
import 'package:cached_network_image/cached_network_image.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/domain/models/track.dart';
import 'package:sonora/shared/format.dart';

class NowPlayingScreen extends ConsumerWidget {
  const NowPlayingScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final playback = ref.watch(playbackControllerProvider);
    final controller = ref.read(playbackControllerProvider.notifier);
    final current = playback.current;
    final duration = playback.duration ?? Duration.zero;
    final position = playback.position > duration && duration > Duration.zero
        ? duration
        : playback.position;

    return Scaffold(
      appBar: AppBar(title: const Text('Now Playing')),
      body: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          children: [
            Expanded(
              child: Center(
                child: AspectRatio(
                  aspectRatio: 1,
                  child: ClipRRect(
                    borderRadius: BorderRadius.circular(16),
                    child: current?.artUri == null
                        ? ColoredBox(
                            color: Theme.of(context).colorScheme.surfaceContainerHighest,
                            child: const Icon(Icons.album, size: 96),
                          )
                        : CachedNetworkImage(
                            imageUrl: current!.artUri.toString(),
                            fit: BoxFit.cover,
                          ),
                  ),
                ),
              ),
            ),
            const SizedBox(height: 24),
            Text(
              current?.title ?? 'Nothing playing',
              style: Theme.of(context).textTheme.headlineSmall,
              textAlign: TextAlign.center,
            ),
            const SizedBox(height: 8),
            Text(
              current?.artist ?? '',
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
            if (current != null)
              LikeButton(track: _trackFromMedia(current)),
            const SizedBox(height: 8),
            Row(
              mainAxisAlignment: MainAxisAlignment.spaceEvenly,
              children: [
                IconButton(
                  onPressed: controller.toggleShuffle,
                  icon: Icon(
                    Icons.shuffle,
                    color: playback.shuffleMode == AudioServiceShuffleMode.none
                        ? null
                        : Theme.of(context).colorScheme.primary,
                  ),
                ),
                IconButton(
                  onPressed: controller.skipToPrevious,
                  icon: const Icon(Icons.skip_previous),
                  iconSize: 36,
                ),
                IconButton.filled(
                  onPressed: controller.togglePlayPause,
                  icon: Icon(playback.playing ? Icons.pause : Icons.play_arrow),
                  iconSize: 36,
                ),
                IconButton(
                  onPressed: controller.skipToNext,
                  icon: const Icon(Icons.skip_next),
                  iconSize: 36,
                ),
                IconButton(
                  onPressed: controller.cycleRepeat,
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
    );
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
            ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('$error')));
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

