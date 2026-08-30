import 'package:json_annotation/json_annotation.dart';
import 'package:sonora/data/api/dtos/search_dtos.dart';

part 'playlist_dtos.g.dart';

@JsonSerializable()
class PlaylistSummaryDto {
  const PlaylistSummaryDto({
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

  factory PlaylistSummaryDto.fromJson(Map<String, dynamic> json) => _$PlaylistSummaryDtoFromJson(json);

  Map<String, dynamic> toJson() => _$PlaylistSummaryDtoToJson(this);
}

@JsonSerializable(explicitToJson: true)
class PlaylistItemDto {
  const PlaylistItemDto({
    required this.trackId,
    required this.position,
    required this.addedAt,
    this.track,
  });

  final String trackId;
  final int position;
  final DateTime addedAt;
  final SearchTrackDto? track;

  factory PlaylistItemDto.fromJson(Map<String, dynamic> json) => _$PlaylistItemDtoFromJson(json);

  Map<String, dynamic> toJson() => _$PlaylistItemDtoToJson(this);
}

@JsonSerializable(explicitToJson: true)
class PlaylistDetailDto {
  const PlaylistDetailDto({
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
  final List<PlaylistItemDto> items;

  factory PlaylistDetailDto.fromJson(Map<String, dynamic> json) => _$PlaylistDetailDtoFromJson(json);

  Map<String, dynamic> toJson() => _$PlaylistDetailDtoToJson(this);
}

@JsonSerializable(createFactory: false)
class CreatePlaylistRequest {
  const CreatePlaylistRequest({required this.name, this.description});

  final String name;
  final String? description;

  Map<String, dynamic> toJson() => _$CreatePlaylistRequestToJson(this);
}

@JsonSerializable(createFactory: false)
class PatchPlaylistRequest {
  const PatchPlaylistRequest({this.name, this.description});

  final String? name;
  final String? description;

  Map<String, dynamic> toJson() => _$PatchPlaylistRequestToJson(this);
}

@JsonSerializable(createFactory: false)
class PlaylistTrackIdsRequest {
  const PlaylistTrackIdsRequest({required this.trackIds, this.position});

  final List<String> trackIds;
  final int? position;

  Map<String, dynamic> toJson() => _$PlaylistTrackIdsRequestToJson(this);
}

@JsonSerializable(createFactory: false)
class ReorderPlaylistItemsRequest {
  const ReorderPlaylistItemsRequest({required this.from, required this.to});

  final int from;
  final int to;

  Map<String, dynamic> toJson() => _$ReorderPlaylistItemsRequestToJson(this);
}
