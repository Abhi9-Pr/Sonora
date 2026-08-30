namespace Sonora.Application.Auth;

public interface IRefreshTokenService
{
    (string Raw, string Hash) Issue();

    string Hash(string rawToken);
}
