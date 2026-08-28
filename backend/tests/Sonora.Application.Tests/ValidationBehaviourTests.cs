using FluentValidation;
using MediatR;
using Sonora.Application.Common.Behaviours;
using Xunit;
using ValidationException = Sonora.Application.Common.Exceptions.ValidationException;

namespace Sonora.Application.Tests;

public sealed class ValidationBehaviourTests
{
    [Fact]
    public async Task Handle_throws_when_validator_fails()
    {
        var behaviour = new ValidationBehaviour<PingRequest, string>([new PingRequestValidator()]);

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => behaviour.Handle(new PingRequest { Name = "" }, () => Task.FromResult("ok"), CancellationToken.None));

        Assert.Contains("Name", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Handle_calls_next_when_valid()
    {
        var behaviour = new ValidationBehaviour<PingRequest, string>([new PingRequestValidator()]);

        var result = await behaviour.Handle(
            new PingRequest { Name = "ok" },
            () => Task.FromResult("ok"),
            CancellationToken.None);

        Assert.Equal("ok", result);
    }

    [Fact]
    public async Task Handle_skips_validation_when_no_validators()
    {
        var behaviour = new ValidationBehaviour<PingRequest, string>([]);

        var result = await behaviour.Handle(
            new PingRequest { Name = "" },
            () => Task.FromResult("ok"),
            CancellationToken.None);

        Assert.Equal("ok", result);
    }

    private sealed class PingRequest : IRequest<string>
    {
        public string Name { get; init; } = string.Empty;
    }

    private sealed class PingRequestValidator : AbstractValidator<PingRequest>
    {
        public PingRequestValidator()
        {
            RuleFor(request => request.Name).NotEmpty();
        }
    }
}
