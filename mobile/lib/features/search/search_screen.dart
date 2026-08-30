import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/features/search/search_controller.dart';
import 'package:sonora/shared/play_track.dart';
import 'package:sonora/shared/widgets/feedback_states.dart';
import 'package:sonora/shared/widgets/track_list_skeleton.dart';
import 'package:sonora/shared/widgets/track_tile.dart';

class SearchScreen extends ConsumerStatefulWidget {
  const SearchScreen({super.key});

  @override
  ConsumerState<SearchScreen> createState() => _SearchScreenState();
}

class _SearchScreenState extends ConsumerState<SearchScreen> {
  final _query = TextEditingController();

  @override
  void dispose() {
    _query.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final search = ref.watch(searchControllerProvider);

    return Scaffold(
      appBar: AppBar(title: const Text('Search')),
      body: Column(
        children: [
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 8, 16, 8),
            child: TextField(
              controller: _query,
              textInputAction: TextInputAction.search,
              decoration: const InputDecoration(
                hintText: 'Search tracks',
                prefixIcon: Icon(Icons.search),
                border: OutlineInputBorder(),
              ),
              onChanged: ref.read(searchControllerProvider.notifier).onQueryChanged,
            ),
          ),
          Expanded(child: _body(search)),
        ],
      ),
    );
  }

  Widget _body(SearchUiState search) {
    return switch (search.status) {
      SearchStatus.idle => const EmptyState(
          icon: Icons.search,
          title: 'Search for a track',
          message: 'Find music from ad-free sources.',
        ),
      SearchStatus.loading => const TrackListSkeleton(),
      SearchStatus.empty => const EmptyState(
          icon: Icons.music_off,
          title: 'No tracks found',
          message: 'Try a different title or artist.',
        ),
      SearchStatus.error => ErrorState(
          message: search.errorMessage ?? 'Something went wrong. Try again.',
          onRetry: () => ref.read(searchControllerProvider.notifier).retry(),
        ),
      SearchStatus.data => ListView.separated(
          itemCount: search.results.length,
          separatorBuilder: (context, index) => const Divider(height: 1),
          itemBuilder: (context, index) => TrackTile(
            track: search.results[index],
            onTap: () => playSonoraTrack(context, ref, search.results[index]),
          ),
        ),
    };
  }
}
