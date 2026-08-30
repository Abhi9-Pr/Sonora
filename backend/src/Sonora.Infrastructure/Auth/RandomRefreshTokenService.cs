using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Sonora.Application.Auth;

namespace Sonora.Infrastructure.Auth;

public sealed class RandomRefreshTokenService : IRefreshTokenService
{
    public (string Raw, string Hash) Issue()
    {
        var raw = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));
        return (raw, Hash(raw));
    }

    public string Hash(string rawToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rawToken);
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToHexString(bytes);
    }
}
