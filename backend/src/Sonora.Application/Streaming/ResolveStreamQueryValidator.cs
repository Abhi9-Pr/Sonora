using FluentValidation;

namespace Sonora.Application.Streaming;

public sealed class ResolveStreamQueryValidator : AbstractValidator<ResolveStreamQuery>
{
    public ResolveStreamQueryValidator()
    {
        RuleFor(query => query.TrackId).NotEmpty();
    }
}
