// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'library_dtos.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

LibraryItemDto _$LibraryItemDtoFromJson(Map<String, dynamic> json) =>
    LibraryItemDto(
      id: json['id'] as String,
      addedAt: DateTime.parse(json['addedAt'] as String),
      track: SearchTrackDto.fromJson(json['track'] as Map<String, dynamic>),
    );

Map<String, dynamic> _$LibraryItemDtoToJson(LibraryItemDto instance) =>
    <String, dynamic>{
      'id': instance.id,
      'addedAt': instance.addedAt.toIso8601String(),
      'track': instance.track.toJson(),
    };

LibraryPageDto _$LibraryPageDtoFromJson(Map<String, dynamic> json) =>
    LibraryPageDto(
      items: (json['items'] as List<dynamic>)
          .map((e) => LibraryItemDto.fromJson(e as Map<String, dynamic>))
          .toList(),
      nextCursor: json['nextCursor'] as String?,
    );

Map<String, dynamic> _$LibraryPageDtoToJson(LibraryPageDto instance) =>
    <String, dynamic>{
      'items': instance.items.map((e) => e.toJson()).toList(),
      'nextCursor': instance.nextCursor,
    };
