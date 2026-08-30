import 'package:dio/dio.dart';
import 'package:sonora/data/api/dto_mappers.dart';
import 'package:sonora/data/api/api_error_mapper.dart';
import 'package:sonora/data/api/sonora_api.dart';
import 'package:sonora/domain/models/playback_handle.dart';
import 'package:sonora/domain/models/search_page.dart';
import 'package:sonora/domain/repositories/music_repository.dart';

class MusicRepositoryImpl implements MusicRepository {
  MusicRepositoryImpl(this._api);

  final SonoraApi _api;

  @override
  Future<SearchPage> search({
    required String q,
    bool adFreeOnly = true,
    int limit = 25,
  }) async {
    try {
      final dto = await _api.search(q: q, adFreeOnly: adFreeOnly, limit: limit);
      return DtoMappers.toSearchPage(dto);
    } on DioException catch (error) {
      Error.throwWithStackTrace(ApiErrorMapper.fromDio(error), StackTrace.current);
    }
  }

  @override
  Future<PlaybackHandle> resolveStream({
    required String trackId,
    bool adFreeOnly = true,
  }) async {
    try {
      final dto = await _api.resolveStream(trackId: trackId, adFreeOnly: adFreeOnly);
      return DtoMappers.toPlaybackHandle(dto);
    } on DioException catch (error) {
      Error.throwWithStackTrace(ApiErrorMapper.fromDio(error), StackTrace.current);
    }
  }
}
