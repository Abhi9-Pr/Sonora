// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'playlist_dtos.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

PlaylistSummaryDto _$PlaylistSummaryDtoFromJson(Map<String, dynamic> json) =>
    PlaylistSummaryDto(
      id: json['id'] as String,
      name: json['name'] as String,
      description: json['description'] as String?,
      itemCount: (json['itemCount'] as num).toInt(),
      createdAt: DateTime.parse(json['createdAt'] as String),
      updatedAt: DateTime.parse(json['updatedAt'] as String),
    );

Map<String, dynamic> _$PlaylistSummaryDtoToJson(PlaylistSummaryDto instance) =>
    <String, dynamic>{
      'id': instance.id,
      'name': instance.name,
      'description': instance.description,
      'itemCount': instance.itemCount,
      'createdAt': instance.createdAt.toIso8601String(),
      'updatedAt': instance.updatedAt.toIso8601String(),
    };

PlaylistItemDto _$PlaylistItemDtoFromJson(Map<String, dynamic> json) =>
    PlaylistItemDto(
      trackId: json['trackId'] as String,
      position: (json['position'] as num).toInt(),
      addedAt: DateTime.parse(json['addedAt'] as String),
      track: json['track'] == null
          ? null
          : SearchTrackDto.fromJson(json['track'] as Map<String, dynamic>),
    );

Map<String, dynamic> _$PlaylistItemDtoToJson(PlaylistItemDto instance) =>
    <String, dynamic>{
      'trackId': instance.trackId,
      'position': instance.position,
      'addedAt': instance.addedAt.toIso8601String(),
      'track': instance.track?.toJson(),
    };

PlaylistDetailDto _$PlaylistDetailDtoFromJson(Map<String, dynamic> json) =>
    PlaylistDetailDto(
      id: json['id'] as String,
      name: json['name'] as String,
      description: json['description'] as String?,
      createdAt: DateTime.parse(json['createdAt'] as String),
      updatedAt: DateTime.parse(json['updatedAt'] as String),
      items: (json['items'] as List<dynamic>)
          .map((e) => PlaylistItemDto.fromJson(e as Map<String, dynamic>))
          .toList(),
    );

Map<String, dynamic> _$PlaylistDetailDtoToJson(PlaylistDetailDto instance) =>
    <String, dynamic>{
      'id': instance.id,
      'name': instance.name,
      'description': instance.description,
      'createdAt': instance.createdAt.toIso8601String(),
      'updatedAt': instance.updatedAt.toIso8601String(),
      'items': instance.items.map((e) => e.toJson()).toList(),
    };

Map<String, dynamic> _$CreatePlaylistRequestToJson(
  CreatePlaylistRequest instance,
) => <String, dynamic>{
  'name': instance.name,
  'description': instance.description,
};

Map<String, dynamic> _$PatchPlaylistRequestToJson(
  PatchPlaylistRequest instance,
) => <String, dynamic>{
  'name': instance.name,
  'description': instance.description,
};

Map<String, dynamic> _$PlaylistTrackIdsRequestToJson(
  PlaylistTrackIdsRequest instance,
) => <String, dynamic>{
  'trackIds': instance.trackIds,
  'position': instance.position,
};

Map<String, dynamic> _$ReorderPlaylistItemsRequestToJson(
  ReorderPlaylistItemsRequest instance,
) => <String, dynamic>{'from': instance.from, 'to': instance.to};
