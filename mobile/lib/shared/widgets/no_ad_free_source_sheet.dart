import 'package:flutter/material.dart';

class NoAdFreeSourceSheet extends StatelessWidget {
  const NoAdFreeSourceSheet({super.key});

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: Padding(
        padding: const EdgeInsets.fromLTRB(24, 16, 24, 24),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Text(
              'No ad-free source',
              style: Theme.of(context).textTheme.titleLarge,
            ),
            const SizedBox(height: 8),
            const Text(
              'This track is only available from sources that include ads.',
            ),
            const SizedBox(height: 16),
            const FilledButton(
              onPressed: null,
              child: Text('Play from YouTube (ads)'),
            ),
          ],
        ),
      ),
    );
  }
}
