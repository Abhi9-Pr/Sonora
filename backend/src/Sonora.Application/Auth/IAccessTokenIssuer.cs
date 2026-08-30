using Sonora.Domain.Entities;

namespace Sonora.Application.Auth;

public interface IAccessTokenIssuer
{
    TimeSpan Lifetime { get; }

    string Create(User user);
}
