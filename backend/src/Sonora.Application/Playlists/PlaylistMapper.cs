using Sonora.Application.Library;
using Sonora.Domain.Entities;

namespace Sonora.Application.Playlists;

internal static class PlaylistMapper
{
    public static PlaylistSummaryDto ToSummary(Playlist playlist, int itemCount) =>
        new(playlist.Id, playlist.Name, playlist.Description, itemCount, playlist.CreatedAt, playlist.UpdatedAt);

    public static async Task<PlaylistDetailDto> ToDetailAsync(
        Playlist playlist,
        ITrackReadRepository tracks,
        CancellationToken cancellationToken)
    {
        var ids = playlist.Items.Select(item => item.TrackId).Distinct().ToArray();
        var dtos = ids.Length == 0
            ? new Dictionary<Guid, Search.SearchTrackDto>()
            : await tracks.GetDtosAsync(ids, cancellationToken).ConfigureAwait(false);

        var items = playlist.Items
            .OrderBy(item => item.Position)
            .Select(item => new PlaylistItemDto(
                item.TrackId,
                item.Position,
                item.AddedAt,
                dtos.GetValueOrDefault(item.TrackId)))
            .ToArray();

        return new PlaylistDetailDto(
            playlist.Id,
            playlist.Name,
            playlist.Description,
            playlist.CreatedAt,
            playlist.UpdatedAt,
            items);
    }
}
