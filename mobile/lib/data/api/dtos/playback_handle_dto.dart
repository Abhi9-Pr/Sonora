import 'package:json_annotation/json_annotation.dart';

part 'playback_handle_dto.g.dart';

sealed class PlaybackHandleDto {
  const PlaybackHandleDto();

  factory PlaybackHandleDto.fromJson(Map<String, dynamic> json) {
    return switch (json['kind'] as String?) {
      'direct' => DirectStreamDto.fromJson(json),
      'spotify' => SpotifyUriDto.fromJson(json),
      'youtube' => YouTubeVideoDto.fromJson(json),
      'local' => LocalFileDto.fromJson(json),
      final kind => throw FormatException('Unknown playback handle kind: $kind'),
    };
  }

  Map<String, dynamic> toJson();
}

@JsonSerializable()
class DirectStreamDto extends PlaybackHandleDto {
  const DirectStreamDto({
    required this.kind,
    required this.uri,
    required this.mimeType,
    this.bitrate,
    this.expiresAt,
  });

  final String kind;
  final String uri;
  final String mimeType;
  final int? bitrate;
  final DateTime? expiresAt;

  factory DirectStreamDto.fromJson(Map<String, dynamic> json) =>
      _$DirectStreamDtoFromJson(json);

  @override
  Map<String, dynamic> toJson() => _$DirectStreamDtoToJson(this);
}

@JsonSerializable()
class SpotifyUriDto extends PlaybackHandleDto {
  const SpotifyUriDto({
    required this.kind,
    required this.uri,
  });

  final String kind;
  final String uri;

  factory SpotifyUriDto.fromJson(Map<String, dynamic> json) =>
      _$SpotifyUriDtoFromJson(json);

  @override
  Map<String, dynamic> toJson() => _$SpotifyUriDtoToJson(this);
}

@JsonSerializable()
class YouTubeVideoDto extends PlaybackHandleDto {
  const YouTubeVideoDto({
    required this.kind,
    required this.id,
    required this.adsExpected,
  });

  final String kind;
  final String id;
  final bool adsExpected;

  factory YouTubeVideoDto.fromJson(Map<String, dynamic> json) =>
      _$YouTubeVideoDtoFromJson(json);

  @override
  Map<String, dynamic> toJson() => _$YouTubeVideoDtoToJson(this);
}

@JsonSerializable()
class LocalFileDto extends PlaybackHandleDto {
  const LocalFileDto({
    required this.kind,
    required this.path,
  });

  final String kind;
  final String path;

  factory LocalFileDto.fromJson(Map<String, dynamic> json) =>
      _$LocalFileDtoFromJson(json);

  @override
  Map<String, dynamic> toJson() => _$LocalFileDtoToJson(this);
}
