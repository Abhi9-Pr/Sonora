using System.Security.Claims;
using Sonora.Application.Auth;
using Sonora.Application.Common.Exceptions;

namespace Sonora.Api.Auth;

public sealed class HttpCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _http;

    public HttpCurrentUser(IHttpContextAccessor http)
    {
        _http = http;
    }

    public bool IsAuthenticated =>
        _http.HttpContext?.User.Identity?.IsAuthenticated == true;

    public Guid UserId => Guid.Parse(RequireClaim(ClaimTypes.NameIdentifier, "sub"));

    public string Email => RequireClaim(ClaimTypes.Email, "email");

    public string Name => RequireClaim(ClaimTypes.Name, "name");

    private string RequireClaim(params string[] types)
    {
        var user = _http.HttpContext?.User
                   ?? throw new UnauthorizedException();
        if (user.Identity?.IsAuthenticated != true)
        {
            throw new UnauthorizedException();
        }

        foreach (var type in types)
        {
            var value = user.FindFirstValue(type);
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        throw new UnauthorizedException();
    }
}
