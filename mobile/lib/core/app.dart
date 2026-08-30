import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:sonora/core/constants/app_constants.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/core/router/app_router.dart';
import 'package:sonora/core/theme/app_theme.dart';

final scaffoldMessengerKey = GlobalKey<ScaffoldMessengerState>();

class SonoraApp extends ConsumerStatefulWidget {
  const SonoraApp({super.key});

  @override
  ConsumerState<SonoraApp> createState() => _SonoraAppState();
}

class _SonoraAppState extends ConsumerState<SonoraApp> with WidgetsBindingObserver {
  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addObserver(this);
  }

  @override
  void dispose() {
    WidgetsBinding.instance.removeObserver(this);
    super.dispose();
  }

  @override
  void didChangeAppLifecycleState(AppLifecycleState state) {
    if (state == AppLifecycleState.resumed && ref.read(authControllerProvider).signedIn) {
      unawaited(ref.read(libraryControllerProvider.notifier).sync());
    }
  }

  @override
  Widget build(BuildContext context) {
    ref.listen(authControllerProvider, (previous, next) {
      if (next.signedIn && previous?.signedIn != true) {
        unawaited(ref.read(libraryControllerProvider.notifier).sync());
      }
      if (!next.signedIn && previous?.signedIn == true) {
        unawaited(ref.read(libraryControllerProvider.notifier).clearLocal());
      }
    });
    ref.listen(playbackFailuresProvider, (previous, next) {
      final message = next.valueOrNull;
      if (message == null) {
        return;
      }
      scaffoldMessengerKey.currentState?.showSnackBar(
        SnackBar(content: Text(message), behavior: SnackBarBehavior.floating),
      );
    });

    final router = ref.watch(goRouterProvider);
    return MaterialApp.router(
      title: AppConstants.appName,
      theme: AppTheme.dark(),
      themeMode: ThemeMode.dark,
      scaffoldMessengerKey: scaffoldMessengerKey,
      routerConfig: router,
    );
  }
}
