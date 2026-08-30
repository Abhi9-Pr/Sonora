using MediatR;
using Sonora.Application.Auth;

namespace Sonora.Api.Endpoints;

public sealed class AuthEndpoints : IEndpointGroup
{
    public static void Map(RouteGroupBuilder group)
    {
        var auth = group.MapGroup("/auth").AllowAnonymous();
        auth.MapPost("/register", RegisterAsync);
        auth.MapPost("/login", LoginAsync);
        auth.MapPost("/refresh", RefreshAsync);
        auth.MapPost("/logout", LogoutAsync);
    }

    void IEndpointGroup.Map(RouteGroupBuilder group) => Map(group);

    private static async Task<IResult> RegisterAsync(
        RegisterUserCommand command,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Results.Created("/v1/auth/login", result);
    }

    private static async Task<IResult> LoginAsync(
        LoginCommand command,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Results.Ok(result);
    }

    private static async Task<IResult> RefreshAsync(
        RefreshTokenCommand command,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Results.Ok(result);
    }

    private static async Task<IResult> LogoutAsync(
        LogoutCommand command,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Results.NoContent();
    }
}
