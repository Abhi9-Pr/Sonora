using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics;
using Sonora.Application.Common.Exceptions;

namespace Sonora.Api.Http;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString() ?? httpContext.TraceIdentifier;
        var status = ExceptionMapping.StatusCode(exception);
        var body = ExceptionMapping.ToErrorResponse(exception, traceId);

        if (status >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception. TraceId {TraceId}", traceId);
        }
        else
        {
            _logger.LogWarning(exception, "Request failed with {Error}. TraceId {TraceId}", body.Error, traceId);
        }

        if (exception is RateLimitedException rateLimited)
        {
            httpContext.Response.Headers.RetryAfter = rateLimited.RetryAfterSeconds.ToString();
        }

        httpContext.Response.StatusCode = status;
        httpContext.Response.ContentType = "application/json";
        await httpContext.Response.WriteAsJsonAsync(body, SerializerOptions, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
