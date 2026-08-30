import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/domain/models/track.dart';
import 'package:sonora/features/library/create_playlist_dialog.dart';

class AddToPlaylistSheet extends ConsumerWidget {
  const AddToPlaylistSheet({super.key, required this.track});

  final Track track;

  static Future<void> show(BuildContext context, Track track) {
    return showModalBottomSheet<void>(
      context: context,
      builder: (context) => AddToPlaylistSheet(track: track),
    );
  }

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final playlists = ref.watch(libraryControllerProvider).playlists;

    return SafeArea(
      child: Column(
        mainAxisSize: MainAxisSize.min,
        children: [
          ListTile(
            title: Text('Add to playlist', style: Theme.of(context).textTheme.titleMedium),
            subtitle: Text(track.title, maxLines: 1, overflow: TextOverflow.ellipsis),
          ),
          ListTile(
            leading: const Icon(Icons.add),
            title: const Text('New playlist'),
            onTap: () async {
              Navigator.of(context).pop();
              final name = await CreatePlaylistDialog.show(context);
              if (name == null || !context.mounted) {
                return;
              }
              try {
                final playlist = await ref.read(libraryControllerProvider.notifier).createPlaylist(name);
                await ref.read(libraryControllerProvider.notifier).addToPlaylist(playlist.id, track);
              } catch (error) {
                if (context.mounted) {
                  ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('$error')));
                }
              }
            },
          ),
          const Divider(height: 1),
          if (playlists.isEmpty)
            const Padding(
              padding: EdgeInsets.all(24),
              child: Text('No playlists yet.'),
            )
          else
            ConstrainedBox(
              constraints: BoxConstraints(maxHeight: MediaQuery.sizeOf(context).height * 0.45),
              child: ListView.builder(
                shrinkWrap: true,
                itemCount: playlists.length,
                itemBuilder: (context, index) {
                  final playlist = playlists[index];
                  return ListTile(
                    leading: const Icon(Icons.queue_music),
                    title: Text(playlist.name),
                    subtitle: Text('${playlist.itemCount} tracks'),
                    onTap: () async {
                      Navigator.of(context).pop();
                      try {
                        await ref.read(libraryControllerProvider.notifier).addToPlaylist(playlist.id, track);
                      } catch (error) {
                        if (context.mounted) {
                          ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('$error')));
                        }
                      }
                    },
                  );
                },
              ),
            ),
        ],
      ),
    );
  }
}
