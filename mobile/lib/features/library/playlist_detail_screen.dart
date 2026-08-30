import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/shared/play_track.dart';
import 'package:sonora/shared/widgets/track_tile.dart';

class PlaylistDetailScreen extends ConsumerWidget {
  const PlaylistDetailScreen({super.key, required this.playlistId});

  final String playlistId;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final state = ref.watch(playlistDetailControllerProvider(playlistId));
    final playlist = state.playlist;

    return Scaffold(
      appBar: AppBar(
        title: Text(playlist?.name ?? 'Playlist'),
      ),
      body: playlist == null
          ? Center(
              child: state.loading
                  ? const CircularProgressIndicator()
                  : Text(state.error ?? 'Playlist not found.'),
            )
          : RefreshIndicator(
              onRefresh: () => ref.read(playlistDetailControllerProvider(playlistId).notifier).refresh(),
              child: playlist.items.isEmpty
                  ? ListView(
                      children: const [
                        SizedBox(height: 120),
                        Center(child: Text('This playlist is empty.')),
                      ],
                    )
                  : ReorderableListView.builder(
                      itemCount: playlist.items.length,
                      onReorderItem: (oldIndex, newIndex) async {
                        try {
                          await ref
                              .read(playlistDetailControllerProvider(playlistId).notifier)
                              .reorder(oldIndex, newIndex);
                        } catch (error) {
                          if (context.mounted) {
                            ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('$error')));
                          }
                        }
                      },
                      itemBuilder: (context, index) {
                        final item = playlist.items[index];
                        return Dismissible(
                          key: ValueKey(item.track.id),
                          direction: DismissDirection.endToStart,
                          background: Container(
                            alignment: Alignment.centerRight,
                            color: Theme.of(context).colorScheme.error,
                            padding: const EdgeInsets.symmetric(horizontal: 16),
                            child: const Icon(Icons.delete, color: Colors.white),
                          ),
                          onDismissed: (_) async {
                            try {
                              await ref
                                  .read(playlistDetailControllerProvider(playlistId).notifier)
                                  .removeTrack(item.track.id);
                            } catch (error) {
                              if (context.mounted) {
                                ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('$error')));
                              }
                            }
                          },
                          child: TrackTile(
                            track: item.track,
                            onTap: () => playSonoraTrack(context, ref, item.track),
                          ),
                        );
                      },
                    ),
            ),
    );
  }
}
