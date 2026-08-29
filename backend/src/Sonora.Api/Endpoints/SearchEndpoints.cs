using MediatR;
using Sonora.Application.Search;

namespace Sonora.Api.Endpoints;

public sealed class SearchEndpoints : IEndpointGroup
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/search", SearchAsync);
    }

    void IEndpointGroup.Map(RouteGroupBuilder group) => Map(group);

    private static async Task<IResult> SearchAsync(
        string q,
        IMediator mediator,
        string? types,
        string? sources,
        bool adFreeOnly = true,
        int limit = 25,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(
                new SearchTracksQuery(q, Split(sources), adFreeOnly, limit, Split(types)),
                cancellationToken)
            .ConfigureAwait(false);
        return Results.Ok(result);
    }

    private static string[]? Split(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
