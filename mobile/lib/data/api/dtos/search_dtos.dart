import 'package:json_annotation/json_annotation.dart';

part 'search_dtos.g.dart';

@JsonSerializable()
class SearchSourceDto {
  const SearchSourceDto({
    required this.key,
    required this.adFree,
    this.bitrate,
    required this.confidence,
  });

  final String key;
  final bool adFree;
  final int? bitrate;
  final double confidence;

  factory SearchSourceDto.fromJson(Map<String, dynamic> json) =>
      _$SearchSourceDtoFromJson(json);

  Map<String, dynamic> toJson() => _$SearchSourceDtoToJson(this);
}

@JsonSerializable()
class SearchTrackDto {
  const SearchTrackDto({
    required this.trackId,
    required this.title,
    required this.artists,
    this.durationMs,
    this.artworkUrl,
    required this.sources,
    required this.bestSource,
  });

  final String trackId;
  final String title;
  final List<String> artists;
  final int? durationMs;
  final String? artworkUrl;
  final List<SearchSourceDto> sources;
  final String bestSource;

  factory SearchTrackDto.fromJson(Map<String, dynamic> json) =>
      _$SearchTrackDtoFromJson(json);

  Map<String, dynamic> toJson() => _$SearchTrackDtoToJson(this);
}

@JsonSerializable()
class SearchResultDto {
  const SearchResultDto({
    required this.results,
    required this.degradedSources,
  });

  final List<SearchTrackDto> results;
  final List<String> degradedSources;

  factory SearchResultDto.fromJson(Map<String, dynamic> json) =>
      _$SearchResultDtoFromJson(json);

  Map<String, dynamic> toJson() => _$SearchResultDtoToJson(this);
}
