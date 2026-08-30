using MediatR;
using Sonora.Application.Library;

namespace Sonora.Api.Endpoints;

public sealed class LibraryEndpoints : IEndpointGroup
{
    public static void Map(RouteGroupBuilder group)
    {
        var library = group.MapGroup("/library/tracks");
        library.MapGet("", ListAsync);
        library.MapPut("/{trackId:guid}", LikeAsync);
        library.MapDelete("/{trackId:guid}", UnlikeAsync);
    }

    void IEndpointGroup.Map(RouteGroupBuilder group) => Map(group);

    private static async Task<IResult> ListAsync(
        IMediator mediator,
        string? cursor,
        int limit = 50,
        CancellationToken cancellationToken = default)
    {
        var page = await mediator.Send(new ListLibraryTracksQuery(cursor, limit), cancellationToken)
            .ConfigureAwait(false);
        return Results.Ok(page);
    }

    private static async Task<IResult> LikeAsync(
        Guid trackId,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new LikeTrackCommand(trackId), cancellationToken).ConfigureAwait(false);
        return Results.NoContent();
    }

    private static async Task<IResult> UnlikeAsync(
        Guid trackId,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new UnlikeTrackCommand(trackId), cancellationToken).ConfigureAwait(false);
        return Results.NoContent();
    }
}
