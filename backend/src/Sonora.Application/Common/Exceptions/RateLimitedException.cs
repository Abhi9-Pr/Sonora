namespace Sonora.Application.Common.Exceptions;

public sealed class RateLimitedException : Exception
{
    public RateLimitedException(int retryAfterSeconds, string message = "Too many requests.")
        : base(message)
    {
        if (retryAfterSeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(retryAfterSeconds));
        }

        RetryAfterSeconds = retryAfterSeconds;
    }

    public int RetryAfterSeconds { get; }
}
