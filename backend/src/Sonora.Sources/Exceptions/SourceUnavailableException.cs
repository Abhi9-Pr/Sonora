namespace Sonora.Sources.Exceptions;

public sealed class SourceUnavailableException : Exception
{
    public SourceUnavailableException(string sourceKey, int? statusCode, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceKey);
        SourceKey = sourceKey;
        StatusCode = statusCode;
    }

    public string SourceKey { get; }
    public int? StatusCode { get; }
}
