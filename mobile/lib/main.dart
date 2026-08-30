import 'dart:ui';

import 'package:audio_service/audio_service.dart';
import 'package:audio_session/audio_session.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/core/app.dart';
import 'package:sonora/core/constants/app_constants.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/data/auth/secure_token_store.dart';
import 'package:sonora/data/local/sonora_database.dart';
import 'package:sonora/features/player/sonora_audio_handler.dart';

Future<void> main() async {
  WidgetsFlutterBinding.ensureInitialized();
  FlutterError.onError = (details) {
    FlutterError.dumpErrorToConsole(details);
  };
  PlatformDispatcher.instance.onError = (error, stack) {
    return true;
  };

  final session = await AudioSession.instance;
  await session.configure(const AudioSessionConfiguration.music());

  final tokenStore = SecureTokenStore();
  await tokenStore.hydrate();
  final database = SonoraDatabase(SonoraDatabase.openConnection());

  late final SonoraAudioHandler audioHandler;
  final handler = await AudioService.init(
    builder: () {
      audioHandler = SonoraAudioHandler();
      return audioHandler;
    },
    config: const AudioServiceConfig(
      androidNotificationChannelId: AppConstants.androidNotificationChannelId,
      androidNotificationChannelName: AppConstants.androidNotificationChannelName,
      androidNotificationOngoing: true,
      androidStopForegroundOnPause: true,
    ),
  );

  runApp(
    ProviderScope(
      overrides: [
        audioHandlerProvider.overrideWithValue(handler),
        tokenStoreProvider.overrideWithValue(tokenStore),
        sonoraDatabaseProvider.overrideWithValue(database),
      ],
      child: const SonoraApp(),
    ),
  );
}
