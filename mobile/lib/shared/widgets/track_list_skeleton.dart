import 'package:flutter/material.dart';
import 'package:shimmer/shimmer.dart';

class TrackListSkeleton extends StatelessWidget {
  const TrackListSkeleton({super.key, this.count = 8});

  final int count;

  @override
  Widget build(BuildContext context) {
    final scheme = Theme.of(context).colorScheme;
    return ListView.builder(
      physics: const AlwaysScrollableScrollPhysics(),
      itemCount: count,
      itemBuilder: (context, index) {
        return Shimmer.fromColors(
          baseColor: scheme.surfaceContainerHighest,
          highlightColor: scheme.surfaceContainerHigh,
          child: ListTile(
            leading: Container(
              width: 48,
              height: 48,
              decoration: BoxDecoration(
                color: scheme.surfaceContainerHighest,
                borderRadius: BorderRadius.circular(6),
              ),
            ),
            title: Container(height: 14, color: scheme.surfaceContainerHighest),
            subtitle: Padding(
              padding: const EdgeInsets.only(top: 8),
              child: Container(height: 12, width: 120, color: scheme.surfaceContainerHighest),
            ),
          ),
        );
      },
    );
  }
}
