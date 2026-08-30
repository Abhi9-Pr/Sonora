import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/features/library/create_playlist_dialog.dart';
import 'package:sonora/shared/play_track.dart';
import 'package:sonora/shared/widgets/track_tile.dart';

class LibraryScreen extends ConsumerStatefulWidget {
  const LibraryScreen({super.key});

  @override
  ConsumerState<LibraryScreen> createState() => _LibraryScreenState();
}

class _LibraryScreenState extends ConsumerState<LibraryScreen> with SingleTickerProviderStateMixin {
  late final TabController _tabs;

  @override
  void initState() {
    super.initState();
    _tabs = TabController(length: 2, vsync: this);
    _tabs.addListener(() => setState(() {}));
  }

  @override
  void dispose() {
    _tabs.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final library = ref.watch(libraryControllerProvider);

    return Scaffold(
      appBar: AppBar(
        title: const Text('Library'),
        bottom: TabBar(
          controller: _tabs,
          tabs: const [
            Tab(text: 'Liked'),
            Tab(text: 'Playlists'),
          ],
        ),
      ),
      floatingActionButton: _tabs.index == 1
          ? FloatingActionButton(
              onPressed: _createPlaylist,
              child: const Icon(Icons.add),
            )
          : null,
      body: TabBarView(
        controller: _tabs,
        children: [
          RefreshIndicator(
            onRefresh: () => ref.read(libraryControllerProvider.notifier).sync(),
            child: library.liked.isEmpty
                ? ListView(
                    children: const [
                      SizedBox(height: 120),
                      Center(child: Text('No liked tracks yet.')),
                    ],
                  )
                : ListView.separated(
                    itemCount: library.liked.length,
                    separatorBuilder: (context, index) => const Divider(height: 1),
                    itemBuilder: (context, index) {
                      final item = library.liked[index];
                      return TrackTile(
                        track: item.track,
                        onTap: () => playSonoraTrack(context, ref, item.track),
                      );
                    },
                  ),
          ),
          RefreshIndicator(
            onRefresh: () => ref.read(libraryControllerProvider.notifier).sync(),
            child: library.playlists.isEmpty
                ? ListView(
                    children: const [
                      SizedBox(height: 120),
                      Center(child: Text('No playlists yet.')),
                    ],
                  )
                : ListView.separated(
                    itemCount: library.playlists.length,
                    separatorBuilder: (context, index) => const Divider(height: 1),
                    itemBuilder: (context, index) {
                      final playlist = library.playlists[index];
                      return ListTile(
                        leading: const Icon(Icons.queue_music),
                        title: Text(playlist.name),
                        subtitle: Text('${playlist.itemCount} tracks'),
                        onTap: () => context.push('/playlists/${playlist.id}'),
                        trailing: IconButton(
                          icon: const Icon(Icons.delete_outline),
                          onPressed: () =>
                              ref.read(libraryControllerProvider.notifier).deletePlaylist(playlist.id),
                        ),
                      );
                    },
                  ),
          ),
        ],
      ),
    );
  }

  Future<void> _createPlaylist() async {
    final name = await CreatePlaylistDialog.show(context);
    if (name == null) {
      return;
    }
    try {
      await ref.read(libraryControllerProvider.notifier).createPlaylist(name);
    } catch (error) {
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('$error')));
      }
    }
  }
}
