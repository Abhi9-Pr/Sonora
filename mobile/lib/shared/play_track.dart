import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/data/api/api_error_mapper.dart';
import 'package:sonora/data/api/sonora_api_exception.dart';
import 'package:sonora/domain/models/playback_handle.dart';
import 'package:sonora/domain/models/track.dart';
import 'package:sonora/shared/widgets/no_ad_free_source_sheet.dart';

Future<void> playSonoraTrack(BuildContext context, WidgetRef ref, Track track) async {
  final messenger = ScaffoldMessenger.of(context);
  try {
    final handle = await ref.read(musicRepositoryProvider).resolveStream(trackId: track.id);
    if (!context.mounted) {
      return;
    }
    switch (handle) {
      case DirectStream():
        await ref.read(playbackControllerProvider.notifier).playDirect(track, handle);
      case SpotifyUri() || YouTubeVideo() || LocalFile():
        messenger.showSnackBar(
          const SnackBar(content: Text('not supported yet')),
        );
    }
  } on SonoraApiException catch (error) {
    if (!context.mounted) {
      return;
    }
    if (error.isNoAdFreeSource) {
      await showModalBottomSheet<void>(
        context: context,
        builder: (context) => const NoAdFreeSourceSheet(),
      );
      return;
    }
    messenger.showSnackBar(SnackBar(content: Text(error.message)));
  } catch (error) {
    if (!context.mounted) {
      return;
    }
    messenger.showSnackBar(SnackBar(content: Text(ApiErrorMapper.message(error))));
  }
}
