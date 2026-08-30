import 'package:cached_network_image/cached_network_image.dart';
import 'package:flutter/material.dart';
import 'package:shimmer/shimmer.dart';

class ArtworkImage extends StatelessWidget {
  const ArtworkImage({
    super.key,
    required this.url,
    this.heroTag,
    this.borderRadius = 6,
    this.iconSize = 24,
  });

  final String? url;
  final String? heroTag;
  final double borderRadius;
  final double iconSize;

  @override
  Widget build(BuildContext context) {
    final image = ClipRRect(
      borderRadius: BorderRadius.circular(borderRadius),
      child: url == null || url!.isEmpty
          ? ArtworkPlaceholder(iconSize: iconSize)
          : CachedNetworkImage(
              imageUrl: url!,
              fit: BoxFit.cover,
              placeholder: (context, _) => ArtworkPlaceholder(iconSize: iconSize, shimmer: true),
              errorWidget: (context, _, _) => ArtworkPlaceholder(iconSize: iconSize),
              fadeInDuration: const Duration(milliseconds: 200),
            ),
    );

    if (heroTag == null) {
      return image;
    }
    return Hero(tag: heroTag!, child: image);
  }
}

class ArtworkPlaceholder extends StatelessWidget {
  const ArtworkPlaceholder({super.key, this.iconSize = 24, this.shimmer = false});

  final double iconSize;
  final bool shimmer;

  @override
  Widget build(BuildContext context) {
    final scheme = Theme.of(context).colorScheme;
    final child = ColoredBox(
      color: scheme.surfaceContainerHighest,
      child: Center(child: Icon(Icons.album, size: iconSize, color: scheme.onSurfaceVariant)),
    );
    if (!shimmer) {
      return child;
    }
    return Shimmer.fromColors(
      baseColor: scheme.surfaceContainerHighest,
      highlightColor: scheme.surfaceContainerHigh,
      child: child,
    );
  }
}
