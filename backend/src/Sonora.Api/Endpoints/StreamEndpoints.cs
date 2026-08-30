using System.Text.Json.Serialization;
using MediatR;
using Sonora.Application.Common;
using Sonora.Application.Streaming;

namespace Sonora.Api.Endpoints;

public sealed class StreamEndpoints : IEndpointGroup
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/tracks/{trackId:guid}/stream", ResolveAsync);
    }

    void IEndpointGroup.Map(RouteGroupBuilder group) => Map(group);

    private static async Task<IResult> ResolveAsync(
        Guid trackId,
        IMediator mediator,
        bool adFreeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new ResolveStreamQuery(trackId, adFreeOnly), cancellationToken)
            .ConfigureAwait(false);

        return result switch
        {
            Result<PlaybackHandle>.Ok ok => Results.Ok(ok.Value),
            Result<PlaybackHandle>.NoAdFreeSource none => Results.Json(
                new NoAdFreeSourceBody("no_ad_free_source", none.AvailableWithAds),
                statusCode: StatusCodes.Status409Conflict),
            Result<PlaybackHandle>.Unavailable => Results.Json(
                new { error = "source_unavailable", message = "No playback source could be resolved." },
                statusCode: StatusCodes.Status503ServiceUnavailable),
            _ => Results.Json(
                new { error = "source_unavailable", message = "No playback source could be resolved." },
                statusCode: StatusCodes.Status503ServiceUnavailable)
        };
    }

    private sealed record NoAdFreeSourceBody(
        [property: JsonPropertyName("error")] string Error,
        [property: JsonPropertyName("availableWithAds")] IReadOnlyList<string> AvailableWithAds);
}
