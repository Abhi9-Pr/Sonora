import 'package:sonora/data/api/dtos/library_dtos.dart';
import 'package:sonora/data/api/dtos/playback_handle_dto.dart';
import 'package:sonora/data/api/dtos/playlist_dtos.dart';
import 'package:sonora/data/api/dtos/search_dtos.dart';
import 'package:sonora/data/local/library_local_store.dart';
import 'package:sonora/domain/models/playback_handle.dart';
import 'package:sonora/domain/models/playlist.dart';
import 'package:sonora/domain/models/search_page.dart';
import 'package:sonora/domain/models/track.dart';

class DtoMappers {
  static SearchPage toSearchPage(SearchResultDto dto) => SearchPage(
        results: dto.results.map(toTrack).toList(),
        degradedSources: dto.degradedSources,
      );

  static Track toTrack(SearchTrackDto dto) => Track(
        id: dto.trackId,
        title: dto.title,
        artists: dto.artists,
        duration: dto.durationMs == null ? null : Duration(milliseconds: dto.durationMs!),
        artworkUrl: dto.artworkUrl,
        sources: dto.sources.map(toTrackSource).toList(),
        bestSource: dto.bestSource,
      );

  static Track placeholderTrack(String id) => Track(
        id: id,
        title: 'Unknown track',
        artists: const [],
        sources: const [],
        bestSource: '',
      );

  static PlaylistSummary toPlaylistSummary(PlaylistSummaryDto dto) => PlaylistSummary(
        id: dto.id,
        name: dto.name,
        description: dto.description,
        itemCount: dto.itemCount,
        createdAt: dto.createdAt,
        updatedAt: dto.updatedAt,
      );

  static PlaylistDetail toPlaylistDetail(PlaylistDetailDto dto) => PlaylistDetail(
        id: dto.id,
        name: dto.name,
        description: dto.description,
        createdAt: dto.createdAt,
        updatedAt: dto.updatedAt,
        items: dto.items
            .map(
              (item) => PlaylistEntry(
                position: item.position,
                addedAt: item.addedAt,
                track: item.track == null ? placeholderTrack(item.trackId) : toTrack(item.track!),
              ),
            )
            .toList(),
      );

  static LikedLibraryItem toLikedItem(LibraryItemDto dto) => LikedLibraryItem(
        track: toTrack(dto.track),
        addedAt: dto.addedAt,
      );

  static TrackSource toTrackSource(SearchSourceDto dto) => TrackSource(
        key: dto.key,
        adFree: dto.adFree,
        bitrate: dto.bitrate,
        confidence: dto.confidence,
      );

  static PlaybackHandle toPlaybackHandle(PlaybackHandleDto dto) => switch (dto) {
        DirectStreamDto(:final uri, :final mimeType, :final bitrate, :final expiresAt) =>
          DirectStream(
            uri: Uri.parse(uri),
            mimeType: mimeType,
            bitrate: bitrate,
            expiresAt: expiresAt,
          ),
        SpotifyUriDto(:final uri) => SpotifyUri(uri: uri),
        YouTubeVideoDto(:final id, :final adsExpected) =>
          YouTubeVideo(id: id, adsExpected: adsExpected),
        LocalFileDto(:final path) => LocalFile(path: path),
      };
}
