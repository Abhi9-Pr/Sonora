// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'search_dtos.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

SearchSourceDto _$SearchSourceDtoFromJson(Map<String, dynamic> json) =>
    SearchSourceDto(
      key: json['key'] as String,
      adFree: json['adFree'] as bool,
      bitrate: (json['bitrate'] as num?)?.toInt(),
      confidence: (json['confidence'] as num).toDouble(),
    );

Map<String, dynamic> _$SearchSourceDtoToJson(SearchSourceDto instance) =>
    <String, dynamic>{
      'key': instance.key,
      'adFree': instance.adFree,
      'bitrate': instance.bitrate,
      'confidence': instance.confidence,
    };

SearchTrackDto _$SearchTrackDtoFromJson(Map<String, dynamic> json) =>
    SearchTrackDto(
      trackId: json['trackId'] as String,
      title: json['title'] as String,
      artists: (json['artists'] as List<dynamic>)
          .map((e) => e as String)
          .toList(),
      durationMs: (json['durationMs'] as num?)?.toInt(),
      artworkUrl: json['artworkUrl'] as String?,
      sources: (json['sources'] as List<dynamic>)
          .map((e) => SearchSourceDto.fromJson(e as Map<String, dynamic>))
          .toList(),
      bestSource: json['bestSource'] as String,
    );

Map<String, dynamic> _$SearchTrackDtoToJson(SearchTrackDto instance) =>
    <String, dynamic>{
      'trackId': instance.trackId,
      'title': instance.title,
      'artists': instance.artists,
      'durationMs': instance.durationMs,
      'artworkUrl': instance.artworkUrl,
      'sources': instance.sources,
      'bestSource': instance.bestSource,
    };

SearchResultDto _$SearchResultDtoFromJson(Map<String, dynamic> json) =>
    SearchResultDto(
      results: (json['results'] as List<dynamic>)
          .map((e) => SearchTrackDto.fromJson(e as Map<String, dynamic>))
          .toList(),
      degradedSources: (json['degradedSources'] as List<dynamic>)
          .map((e) => e as String)
          .toList(),
    );

Map<String, dynamic> _$SearchResultDtoToJson(SearchResultDto instance) =>
    <String, dynamic>{
      'results': instance.results,
      'degradedSources': instance.degradedSources,
    };
