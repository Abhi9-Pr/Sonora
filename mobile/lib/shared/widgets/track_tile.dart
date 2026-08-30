import 'package:cached_network_image/cached_network_image.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/domain/models/track.dart';
import 'package:sonora/features/library/add_to_playlist_sheet.dart';
import 'package:sonora/shared/format.dart';

class TrackTile extends ConsumerWidget {
  const TrackTile({
    super.key,
    required this.track,
    required this.onTap,
    this.trailing,
  });

  final Track track;
  final VoidCallback onTap;
  final Widget? trailing;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final liked = ref.watch(libraryControllerProvider.select((state) => state.isLiked(track.id)));

    return ListTile(
      onTap: onTap,
      leading: ClipRRect(
        borderRadius: BorderRadius.circular(6),
        child: SizedBox(
          width: 48,
          height: 48,
          child: track.artworkUrl == null
              ? ColoredBox(
                  color: Theme.of(context).colorScheme.surfaceContainerHighest,
                  child: const Icon(Icons.album),
                )
              : CachedNetworkImage(
                  imageUrl: track.artworkUrl!,
                  fit: BoxFit.cover,
                ),
        ),
      ),
      title: Text(track.title, maxLines: 1, overflow: TextOverflow.ellipsis),
      subtitle: Text(
        [
          if (track.artistLine.isNotEmpty) track.artistLine,
          formatDuration(track.duration),
        ].join(' · '),
        maxLines: 1,
        overflow: TextOverflow.ellipsis,
      ),
      trailing: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          IconButton(
            tooltip: liked ? 'Unlike' : 'Like',
            onPressed: () => _toggleLike(context, ref),
            icon: Icon(
              liked ? Icons.favorite : Icons.favorite_border,
              color: liked ? Theme.of(context).colorScheme.primary : null,
            ),
          ),
          trailing ??
              IconButton(
                tooltip: 'Add to playlist',
                onPressed: () => AddToPlaylistSheet.show(context, track),
                icon: const Icon(Icons.playlist_add),
              ),
        ],
      ),
    );
  }

  Future<void> _toggleLike(BuildContext context, WidgetRef ref) async {
    try {
      await ref.read(libraryControllerProvider.notifier).toggleLike(track);
    } catch (error) {
      if (context.mounted) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('$error')));
      }
    }
  }
}
