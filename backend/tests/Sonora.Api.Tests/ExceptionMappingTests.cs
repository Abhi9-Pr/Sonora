using Microsoft.AspNetCore.Http;
using Sonora.Api.Http;
using Sonora.Application.Common.Exceptions;
using Xunit;

namespace Sonora.Api.Tests;

public sealed class ExceptionMappingTests
{
    [Fact]
    public void Validation_maps_to_400()
    {
        var response = ExceptionMapping.ToErrorResponse(new ValidationException("bad field"), "trace");
        Assert.Equal(StatusCodes.Status400BadRequest, ExceptionMapping.StatusCode(new ValidationException("bad field")));
        Assert.Equal("validation_failed", response.Error);
        Assert.Null(response.RetryAfterSeconds);
        Assert.Equal("trace", response.TraceId);
    }

    [Fact]
    public void Not_found_maps_to_404()
    {
        var response = ExceptionMapping.ToErrorResponse(new NotFoundException("missing"), "t");
        Assert.Equal(StatusCodes.Status404NotFound, ExceptionMapping.StatusCode(new NotFoundException("missing")));
        Assert.Equal("not_found", response.Error);
        Assert.Equal("missing", response.Message);
    }

    [Fact]
    public void Unauthorized_maps_to_401()
    {
        Assert.Equal(StatusCodes.Status401Unauthorized, ExceptionMapping.StatusCode(new UnauthorizedException()));
        Assert.Equal("unauthorized", ExceptionMapping.ToErrorResponse(new UnauthorizedException(), "t").Error);
    }

    [Fact]
    public void Rate_limited_maps_to_429_with_retry()
    {
        var exception = new RateLimitedException(30, "slow down");
        var response = ExceptionMapping.ToErrorResponse(exception, "t");
        Assert.Equal(StatusCodes.Status429TooManyRequests, ExceptionMapping.StatusCode(exception));
        Assert.Equal("rate_limited", response.Error);
        Assert.Equal(30, response.RetryAfterSeconds);
    }

    [Fact]
    public void Conflict_maps_to_409()
    {
        var exception = new ConflictException("taken");
        var response = ExceptionMapping.ToErrorResponse(exception, "t");
        Assert.Equal(StatusCodes.Status409Conflict, ExceptionMapping.StatusCode(exception));
        Assert.Equal("conflict", response.Error);
        Assert.Equal("taken", response.Message);
    }

    [Fact]
    public void Unknown_maps_to_500_without_exception_text()
    {
        var response = ExceptionMapping.ToErrorResponse(new InvalidOperationException("secret"), "t");
        Assert.Equal(StatusCodes.Status500InternalServerError, ExceptionMapping.StatusCode(new InvalidOperationException("secret")));
        Assert.Equal("internal_error", response.Error);
        Assert.Equal("An unexpected error occurred.", response.Message);
        Assert.DoesNotContain("secret", response.Message, StringComparison.Ordinal);
    }
}
