using MediatR;
using Microsoft.AspNetCore.Mvc;
using Sonora.Application.Playlists;

namespace Sonora.Api.Endpoints;

public sealed class PlaylistEndpoints : IEndpointGroup
{
    public static void Map(RouteGroupBuilder group)
    {
        var playlists = group.MapGroup("/playlists");
        playlists.MapGet("", ListAsync);
        playlists.MapPost("", CreateAsync);
        playlists.MapGet("/{id:guid}", GetAsync);
        playlists.MapPatch("/{id:guid}", PatchAsync);
        playlists.MapDelete("/{id:guid}", DeleteAsync);
        playlists.MapPost("/{id:guid}/items", AddItemsAsync);
        playlists.MapDelete("/{id:guid}/items", RemoveItemsAsync);
        playlists.MapPut("/{id:guid}/items/reorder", ReorderAsync);
    }

    void IEndpointGroup.Map(RouteGroupBuilder group) => Map(group);

    private static async Task<IResult> ListAsync(IMediator mediator, CancellationToken cancellationToken)
    {
        var playlists = await mediator.Send(new ListPlaylistsQuery(), cancellationToken).ConfigureAwait(false);
        return Results.Ok(playlists);
    }

    private static async Task<IResult> CreateAsync(
        CreatePlaylistCommand command,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var playlist = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Results.Created($"/v1/playlists/{playlist.Id}", playlist);
    }

    private static async Task<IResult> GetAsync(Guid id, IMediator mediator, CancellationToken cancellationToken)
    {
        var playlist = await mediator.Send(new GetPlaylistQuery(id), cancellationToken).ConfigureAwait(false);
        return Results.Ok(playlist);
    }

    private static async Task<IResult> PatchAsync(
        Guid id,
        PatchPlaylistBody body,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var playlist = await mediator
            .Send(new PatchPlaylistCommand(id, body.Name, body.Description), cancellationToken)
            .ConfigureAwait(false);
        return Results.Ok(playlist);
    }

    private static async Task<IResult> DeleteAsync(Guid id, IMediator mediator, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeletePlaylistCommand(id), cancellationToken).ConfigureAwait(false);
        return Results.NoContent();
    }

    private static async Task<IResult> AddItemsAsync(
        Guid id,
        AddPlaylistItemsBody body,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var playlist = await mediator
            .Send(new AddPlaylistItemsCommand(id, body.TrackIds, body.Position), cancellationToken)
            .ConfigureAwait(false);
        return Results.Ok(playlist);
    }

    private static async Task<IResult> RemoveItemsAsync(
        Guid id,
        [FromBody] RemovePlaylistItemsBody body,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new RemovePlaylistItemsCommand(id, body.TrackIds), cancellationToken)
            .ConfigureAwait(false);
        return Results.NoContent();
    }

    private static async Task<IResult> ReorderAsync(
        Guid id,
        ReorderPlaylistItemsBody body,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var playlist = await mediator
            .Send(new ReorderPlaylistItemsCommand(id, body.From, body.To), cancellationToken)
            .ConfigureAwait(false);
        return Results.Ok(playlist);
    }
}

public sealed record PatchPlaylistBody(string? Name, string? Description);

public sealed record AddPlaylistItemsBody(IReadOnlyList<Guid> TrackIds, int? Position);

public sealed record RemovePlaylistItemsBody(IReadOnlyList<Guid> TrackIds);

public sealed record ReorderPlaylistItemsBody(int From, int To);
