using System.Text.Json.Serialization;

namespace Sonora.Api.Http;

public sealed record ErrorResponse(
    [property: JsonPropertyName("error")] string Error,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("retryAfterSeconds")] int? RetryAfterSeconds,
    [property: JsonPropertyName("traceId")] string TraceId);
