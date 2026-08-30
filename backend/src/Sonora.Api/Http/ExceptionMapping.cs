using Sonora.Application.Common.Exceptions;

namespace Sonora.Api.Http;

public static class ExceptionMapping
{
    public static int StatusCode(Exception exception) =>
        exception switch
        {
            ValidationException => StatusCodes.Status400BadRequest,
            NotFoundException => StatusCodes.Status404NotFound,
            UnauthorizedException => StatusCodes.Status401Unauthorized,
            RateLimitedException => StatusCodes.Status429TooManyRequests,
            ConflictException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

    public static ErrorResponse ToErrorResponse(Exception exception, string traceId) =>
        exception switch
        {
            ValidationException ex => new("validation_failed", ex.Message, null, traceId),
            NotFoundException ex => new("not_found", ex.Message, null, traceId),
            UnauthorizedException ex => new("unauthorized", ex.Message, null, traceId),
            RateLimitedException ex => new("rate_limited", ex.Message, ex.RetryAfterSeconds, traceId),
            ConflictException ex => new("conflict", ex.Message, null, traceId),
            _ => new("internal_error", "An unexpected error occurred.", null, traceId)
        };
}
