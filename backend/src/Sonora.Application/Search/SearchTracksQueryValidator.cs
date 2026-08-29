using FluentValidation;

namespace Sonora.Application.Search;

public sealed class SearchTracksQueryValidator : AbstractValidator<SearchTracksQuery>
{
    public SearchTracksQueryValidator()
    {
        RuleFor(query => query.Text)
            .NotEmpty()
            .Length(1, 200);
        RuleFor(query => query.Limit)
            .InclusiveBetween(1, 50);
    }
}
