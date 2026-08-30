import 'package:dio/dio.dart';
import 'package:retrofit/retrofit.dart';
import 'package:sonora/data/api/dtos/auth_dtos.dart';
import 'package:sonora/data/api/dtos/library_dtos.dart';
import 'package:sonora/data/api/dtos/playback_handle_dto.dart';
import 'package:sonora/data/api/dtos/playlist_dtos.dart';
import 'package:sonora/data/api/dtos/search_dtos.dart';

part 'sonora_api.g.dart';

/// REST client. Every path includes `/v1`.
///
/// `API_BASE_URL` (and Dio `baseUrl`) must be the origin only — `scheme://host:port` —
/// with no path. Do not append `/v1`; a doubled prefix is a configuration error.
@RestApi()
abstract class SonoraApi {
  factory SonoraApi(Dio dio, {String baseUrl}) = _SonoraApi;

  @POST('/v1/auth/register')
  Future<AuthResultDto> register(@Body() RegisterRequest body);

  @POST('/v1/auth/login')
  Future<AuthResultDto> login(@Body() LoginRequest body);

  @POST('/v1/auth/refresh')
  Future<AuthResultDto> refresh(@Body() RefreshRequest body);

  @POST('/v1/auth/logout')
  Future<void> logout(@Body() RefreshRequest body);

  @GET('/v1/search')
  Future<SearchResultDto> search({
    @Query('q') required String q,
    @Query('adFreeOnly') bool adFreeOnly = true,
    @Query('limit') int limit = 25,
  });

  @GET('/v1/tracks/{trackId}/stream')
  Future<PlaybackHandleDto> resolveStream({
    @Path('trackId') required String trackId,
    @Query('adFreeOnly') bool adFreeOnly = true,
  });

  @GET('/v1/library/tracks')
  Future<LibraryPageDto> listLibraryTracks({
    @Query('cursor') String? cursor,
    @Query('limit') int limit = 50,
  });

  @PUT('/v1/library/tracks/{trackId}')
  Future<void> likeTrack(@Path('trackId') String trackId);

  @DELETE('/v1/library/tracks/{trackId}')
  Future<void> unlikeTrack(@Path('trackId') String trackId);

  @GET('/v1/playlists')
  Future<List<PlaylistSummaryDto>> listPlaylists();

  @POST('/v1/playlists')
  Future<PlaylistDetailDto> createPlaylist(@Body() CreatePlaylistRequest body);

  @GET('/v1/playlists/{id}')
  Future<PlaylistDetailDto> getPlaylist(@Path('id') String id);

  @PATCH('/v1/playlists/{id}')
  Future<PlaylistDetailDto> patchPlaylist(
    @Path('id') String id,
    @Body() PatchPlaylistRequest body,
  );

  @DELETE('/v1/playlists/{id}')
  Future<void> deletePlaylist(@Path('id') String id);

  @POST('/v1/playlists/{id}/items')
  Future<PlaylistDetailDto> addPlaylistItems(
    @Path('id') String id,
    @Body() PlaylistTrackIdsRequest body,
  );

  @DELETE('/v1/playlists/{id}/items')
  Future<void> removePlaylistItems(
    @Path('id') String id,
    @Body() PlaylistTrackIdsRequest body,
  );

  @PUT('/v1/playlists/{id}/items/reorder')
  Future<PlaylistDetailDto> reorderPlaylistItems(
    @Path('id') String id,
    @Body() ReorderPlaylistItemsRequest body,
  );
}
