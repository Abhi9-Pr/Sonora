import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:sonora/core/di/providers.dart';
import 'package:sonora/features/auth/login_screen.dart';
import 'package:sonora/features/auth/register_screen.dart';
import 'package:sonora/features/library/library_screen.dart';
import 'package:sonora/features/library/playlist_detail_screen.dart';
import 'package:sonora/features/player/now_playing_screen.dart';
import 'package:sonora/features/search/search_screen.dart';
import 'package:sonora/shared/widgets/home_shell.dart';

final _rootNavigatorKey = GlobalKey<NavigatorState>();

final goRouterProvider = Provider<GoRouter>((ref) {
  final refresh = ValueNotifier<int>(0);
  ref.listen(authControllerProvider, (_, _) => refresh.value++);
  ref.onDispose(refresh.dispose);

  return GoRouter(
    navigatorKey: _rootNavigatorKey,
    initialLocation: '/search',
    refreshListenable: refresh,
    redirect: (context, state) {
      final auth = ref.read(authControllerProvider);
      if (!auth.ready) {
        return null;
      }
      final loggingIn = state.matchedLocation == '/login' || state.matchedLocation == '/register';
      if (!auth.signedIn) {
        return loggingIn ? null : '/login';
      }
      if (loggingIn) {
        return '/search';
      }
      return null;
    },
    routes: [
      GoRoute(
        path: '/login',
        builder: (context, state) => const LoginScreen(),
      ),
      GoRoute(
        path: '/register',
        builder: (context, state) => const RegisterScreen(),
      ),
      ShellRoute(
        builder: (context, state, child) => HomeShell(child: child),
        routes: [
          GoRoute(
            path: '/search',
            builder: (context, state) => const SearchScreen(),
          ),
          GoRoute(
            path: '/library',
            builder: (context, state) => const LibraryScreen(),
          ),
        ],
      ),
      GoRoute(
        parentNavigatorKey: _rootNavigatorKey,
        path: '/playlists/:id',
        builder: (context, state) => PlaylistDetailScreen(playlistId: state.pathParameters['id']!),
      ),
      GoRoute(
        parentNavigatorKey: _rootNavigatorKey,
        path: '/now-playing',
        builder: (context, state) => const NowPlayingScreen(),
      ),
    ],
  );
});
