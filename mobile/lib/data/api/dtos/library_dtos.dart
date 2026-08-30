import 'package:json_annotation/json_annotation.dart';
import 'package:sonora/data/api/dtos/search_dtos.dart';

part 'library_dtos.g.dart';

@JsonSerializable(explicitToJson: true)
class LibraryItemDto {
  const LibraryItemDto({
    required this.id,
    required this.addedAt,
    required this.track,
  });

  final String id;
  final DateTime addedAt;
  final SearchTrackDto track;

  factory LibraryItemDto.fromJson(Map<String, dynamic> json) => _$LibraryItemDtoFromJson(json);

  Map<String, dynamic> toJson() => _$LibraryItemDtoToJson(this);
}

@JsonSerializable(explicitToJson: true)
class LibraryPageDto {
  const LibraryPageDto({
    required this.items,
    this.nextCursor,
  });

  final List<LibraryItemDto> items;
  final String? nextCursor;

  factory LibraryPageDto.fromJson(Map<String, dynamic> json) => _$LibraryPageDtoFromJson(json);

  Map<String, dynamic> toJson() => _$LibraryPageDtoToJson(this);
}
