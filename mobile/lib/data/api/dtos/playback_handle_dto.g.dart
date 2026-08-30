// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'playback_handle_dto.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

DirectStreamDto _$DirectStreamDtoFromJson(Map<String, dynamic> json) =>
    DirectStreamDto(
      kind: json['kind'] as String,
      uri: json['uri'] as String,
      mimeType: json['mimeType'] as String,
      bitrate: (json['bitrate'] as num?)?.toInt(),
      expiresAt: json['expiresAt'] == null
          ? null
          : DateTime.parse(json['expiresAt'] as String),
    );

Map<String, dynamic> _$DirectStreamDtoToJson(DirectStreamDto instance) =>
    <String, dynamic>{
      'kind': instance.kind,
      'uri': instance.uri,
      'mimeType': instance.mimeType,
      'bitrate': instance.bitrate,
      'expiresAt': instance.expiresAt?.toIso8601String(),
    };

SpotifyUriDto _$SpotifyUriDtoFromJson(Map<String, dynamic> json) =>
    SpotifyUriDto(kind: json['kind'] as String, uri: json['uri'] as String);

Map<String, dynamic> _$SpotifyUriDtoToJson(SpotifyUriDto instance) =>
    <String, dynamic>{'kind': instance.kind, 'uri': instance.uri};

YouTubeVideoDto _$YouTubeVideoDtoFromJson(Map<String, dynamic> json) =>
    YouTubeVideoDto(
      kind: json['kind'] as String,
      id: json['id'] as String,
      adsExpected: json['adsExpected'] as bool,
    );

Map<String, dynamic> _$YouTubeVideoDtoToJson(YouTubeVideoDto instance) =>
    <String, dynamic>{
      'kind': instance.kind,
      'id': instance.id,
      'adsExpected': instance.adsExpected,
    };

LocalFileDto _$LocalFileDtoFromJson(Map<String, dynamic> json) =>
    LocalFileDto(kind: json['kind'] as String, path: json['path'] as String);

Map<String, dynamic> _$LocalFileDtoToJson(LocalFileDto instance) =>
    <String, dynamic>{'kind': instance.kind, 'path': instance.path};
