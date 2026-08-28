namespace Sonora.Application.Common.Exceptions;

public sealed class UnauthorizedException : Exception
{
    public UnauthorizedException(string message = "Unauthorized.")
        : base(message)
    {
    }
}
