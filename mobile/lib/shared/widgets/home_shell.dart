import 'package:flutter/material.dart';
import 'package:go_router/go_router.dart';
import 'package:sonora/shared/widgets/mini_player.dart';

class HomeShell extends StatelessWidget {
  const HomeShell({super.key, required this.child});

  final Widget child;

  @override
  Widget build(BuildContext context) {
    final location = GoRouterState.of(context).uri.path;
    final index = location.startsWith('/library') ? 1 : 0;

    return Scaffold(
      body: child,
      bottomNavigationBar: Column(
        mainAxisSize: MainAxisSize.min,
        children: [
          const MiniPlayer(),
          NavigationBar(
            selectedIndex: index,
            onDestinationSelected: (value) {
              context.go(value == 0 ? '/search' : '/library');
            },
            destinations: const [
              NavigationDestination(
                icon: Icon(Icons.search),
                label: 'Search',
              ),
              NavigationDestination(
                icon: Icon(Icons.library_music_outlined),
                label: 'Library',
              ),
            ],
          ),
        ],
      ),
    );
  }
}
