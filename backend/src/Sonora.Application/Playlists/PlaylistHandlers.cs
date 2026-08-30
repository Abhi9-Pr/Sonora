using MediatR;
using Sonora.Application.Auth;
using Sonora.Application.Common.Exceptions;
using Sonora.Application.Library;
using Sonora.Domain.Entities;

namespace Sonora.Application.Playlists;

public sealed class ListPlaylistsHandler : IRequestHandler<ListPlaylistsQuery, IReadOnlyList<PlaylistSummaryDto>>
{
    private readonly ICurrentUser _user;
    private readonly IPlaylistRepository _playlists;

    public ListPlaylistsHandler(ICurrentUser user, IPlaylistRepository playlists)
    {
        _user = user;
        _playlists = playlists;
    }

    public async Task<IReadOnlyList<PlaylistSummaryDto>> Handle(
        ListPlaylistsQuery request,
        CancellationToken cancellationToken)
    {
        var playlists = await _playlists.ListOwnedAsync(_user.UserId, cancellationToken).ConfigureAwait(false);
        var counts = await _playlists
            .CountItemsAsync(playlists.Select(playlist => playlist.Id).ToArray(), cancellationToken)
            .ConfigureAwait(false);
        return playlists
            .Select(playlist => PlaylistMapper.ToSummary(playlist, counts.GetValueOrDefault(playlist.Id)))
            .ToArray();
    }
}

public sealed class GetPlaylistHandler : IRequestHandler<GetPlaylistQuery, PlaylistDetailDto>
{
    private readonly ICurrentUser _user;
    private readonly IPlaylistRepository _playlists;
    private readonly ITrackReadRepository _tracks;

    public GetPlaylistHandler(ICurrentUser user, IPlaylistRepository playlists, ITrackReadRepository tracks)
    {
        _user = user;
        _playlists = playlists;
        _tracks = tracks;
    }

    public async Task<PlaylistDetailDto> Handle(GetPlaylistQuery request, CancellationToken cancellationToken)
    {
        var playlist = await PlaylistOwnership.RequireOwnedAsync(
                _playlists,
                _user.UserId,
                request.PlaylistId,
                cancellationToken)
            .ConfigureAwait(false);
        return await PlaylistMapper.ToDetailAsync(playlist, _tracks, cancellationToken).ConfigureAwait(false);
    }
}

public sealed class CreatePlaylistHandler : IRequestHandler<CreatePlaylistCommand, PlaylistDetailDto>
{
    private readonly ICurrentUser _user;
    private readonly IPlaylistRepository _playlists;
    private readonly ITrackReadRepository _tracks;

    public CreatePlaylistHandler(ICurrentUser user, IPlaylistRepository playlists, ITrackReadRepository tracks)
    {
        _user = user;
        _playlists = playlists;
        _tracks = tracks;
    }

    public async Task<PlaylistDetailDto> Handle(CreatePlaylistCommand request, CancellationToken cancellationToken)
    {
        var playlist = Playlist.Create(_user.UserId, request.Name, request.Description);
        await _playlists.AddAsync(playlist, cancellationToken).ConfigureAwait(false);
        await _playlists.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await PlaylistMapper.ToDetailAsync(playlist, _tracks, cancellationToken).ConfigureAwait(false);
    }
}

public sealed class PatchPlaylistHandler : IRequestHandler<PatchPlaylistCommand, PlaylistDetailDto>
{
    private readonly ICurrentUser _user;
    private readonly IPlaylistRepository _playlists;
    private readonly ITrackReadRepository _tracks;

    public PatchPlaylistHandler(ICurrentUser user, IPlaylistRepository playlists, ITrackReadRepository tracks)
    {
        _user = user;
        _playlists = playlists;
        _tracks = tracks;
    }

    public async Task<PlaylistDetailDto> Handle(PatchPlaylistCommand request, CancellationToken cancellationToken)
    {
        var playlist = await PlaylistOwnership.RequireOwnedAsync(
                _playlists,
                _user.UserId,
                request.PlaylistId,
                cancellationToken)
            .ConfigureAwait(false);
        if (request.Name is not null)
        {
            playlist.Rename(request.Name);
        }

        if (request.Description is not null)
        {
            playlist.SetDescription(request.Description);
        }

        await _playlists.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await PlaylistMapper.ToDetailAsync(playlist, _tracks, cancellationToken).ConfigureAwait(false);
    }
}

public sealed class DeletePlaylistHandler : IRequestHandler<DeletePlaylistCommand, Unit>
{
    private readonly ICurrentUser _user;
    private readonly IPlaylistRepository _playlists;

    public DeletePlaylistHandler(ICurrentUser user, IPlaylistRepository playlists)
    {
        _user = user;
        _playlists = playlists;
    }

    public async Task<Unit> Handle(DeletePlaylistCommand request, CancellationToken cancellationToken)
    {
        var playlist = await PlaylistOwnership.RequireOwnedAsync(
                _playlists,
                _user.UserId,
                request.PlaylistId,
                cancellationToken)
            .ConfigureAwait(false);
        await _playlists.RemoveAsync(playlist, cancellationToken).ConfigureAwait(false);
        await _playlists.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

public sealed class AddPlaylistItemsHandler : IRequestHandler<AddPlaylistItemsCommand, PlaylistDetailDto>
{
    private readonly ICurrentUser _user;
    private readonly IPlaylistRepository _playlists;
    private readonly ITrackReadRepository _tracks;

    public AddPlaylistItemsHandler(ICurrentUser user, IPlaylistRepository playlists, ITrackReadRepository tracks)
    {
        _user = user;
        _playlists = playlists;
        _tracks = tracks;
    }

    public async Task<PlaylistDetailDto> Handle(AddPlaylistItemsCommand request, CancellationToken cancellationToken)
    {
        var playlist = await PlaylistOwnership.RequireOwnedAsync(
                _playlists,
                _user.UserId,
                request.PlaylistId,
                cancellationToken)
            .ConfigureAwait(false);

        var existing = playlist.Items.Select(item => item.TrackId).ToHashSet();
        var newcomers = request.TrackIds.Where(id => !existing.Contains(id)).Distinct().ToArray();
        foreach (var trackId in newcomers)
        {
            if (!await _tracks.ExistsAsync(trackId, cancellationToken).ConfigureAwait(false))
            {
                throw new NotFoundException("Track was not found.");
            }
        }

        try
        {
            playlist.AddTracks(request.TrackIds, request.Position);
        }
        catch (ArgumentOutOfRangeException)
        {
            throw new ValidationException("Position is outside the playlist.");
        }

        await _playlists.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await PlaylistMapper.ToDetailAsync(playlist, _tracks, cancellationToken).ConfigureAwait(false);
    }
}

public sealed class RemovePlaylistItemsHandler : IRequestHandler<RemovePlaylistItemsCommand, Unit>
{
    private readonly ICurrentUser _user;
    private readonly IPlaylistRepository _playlists;

    public RemovePlaylistItemsHandler(ICurrentUser user, IPlaylistRepository playlists)
    {
        _user = user;
        _playlists = playlists;
    }

    public async Task<Unit> Handle(RemovePlaylistItemsCommand request, CancellationToken cancellationToken)
    {
        var playlist = await PlaylistOwnership.RequireOwnedAsync(
                _playlists,
                _user.UserId,
                request.PlaylistId,
                cancellationToken)
            .ConfigureAwait(false);
        playlist.RemoveTracks(request.TrackIds);
        await _playlists.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

public sealed class ReorderPlaylistItemsHandler : IRequestHandler<ReorderPlaylistItemsCommand, PlaylistDetailDto>
{
    private readonly ICurrentUser _user;
    private readonly IPlaylistRepository _playlists;
    private readonly ITrackReadRepository _tracks;

    public ReorderPlaylistItemsHandler(ICurrentUser user, IPlaylistRepository playlists, ITrackReadRepository tracks)
    {
        _user = user;
        _playlists = playlists;
        _tracks = tracks;
    }

    public async Task<PlaylistDetailDto> Handle(
        ReorderPlaylistItemsCommand request,
        CancellationToken cancellationToken)
    {
        Playlist? playlist = null;
        await _playlists.ExecuteInTransactionAsync(
                async token =>
                {
                    playlist = await PlaylistOwnership.RequireOwnedAsync(
                            _playlists,
                            _user.UserId,
                            request.PlaylistId,
                            token)
                        .ConfigureAwait(false);
                    try
                    {
                        playlist.Reorder(request.From, request.To);
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        throw new ValidationException("from and to must be valid item positions.");
                    }
                },
                cancellationToken)
            .ConfigureAwait(false);

        return await PlaylistMapper.ToDetailAsync(playlist!, _tracks, cancellationToken).ConfigureAwait(false);
    }
}

internal static class PlaylistOwnership
{
    public static async Task<Playlist> RequireOwnedAsync(
        IPlaylistRepository playlists,
        Guid userId,
        Guid playlistId,
        CancellationToken cancellationToken)
    {
        var playlist = await playlists.FindOwnedAsync(userId, playlistId, cancellationToken).ConfigureAwait(false);
        return playlist ?? throw new NotFoundException("Playlist was not found.");
    }
}
