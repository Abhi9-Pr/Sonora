using MediatR;

namespace Sonora.Application.Auth;

public sealed record AuthUserDto(Guid Id, string Email, string DisplayName);

public sealed record AuthResultDto(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    string TokenType,
    AuthUserDto User);

public sealed record RegisterUserCommand(string Email, string Password, string DisplayName)
    : IRequest<AuthResultDto>;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResultDto>;

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResultDto>;

public sealed record LogoutCommand(string RefreshToken) : IRequest<Unit>;
