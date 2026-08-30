import 'package:sonora/domain/models/track.dart';

class PlaylistSummary {
  const PlaylistSummary({
    required this.id,
    required this.name,
    this.description,
    required this.itemCount,
    required this.createdAt,
    required this.updatedAt,
  });

  final String id;
  final String name;
  final String? description;
  final int itemCount;
  final DateTime createdAt;
  final DateTime updatedAt;
}

class PlaylistEntry {
  const PlaylistEntry({
    required this.position,
    required this.addedAt,
    required this.track,
  });

  final int position;
  final DateTime addedAt;
  final Track track;
}

class PlaylistDetail {
  const PlaylistDetail({
    required this.id,
    required this.name,
    this.description,
    required this.createdAt,
    required this.updatedAt,
    required this.items,
  });

  final String id;
  final String name;
  final String? description;
  final DateTime createdAt;
  final DateTime updatedAt;
  final List<PlaylistEntry> items;

  factory PlaylistDetail.fromSummary(PlaylistSummary summary, List<PlaylistEntry> items) => PlaylistDetail(
        id: summary.id,
        name: summary.name,
        description: summary.description,
        createdAt: summary.createdAt,
        updatedAt: summary.updatedAt,
        items: items,
      );
}
