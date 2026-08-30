using FluentValidation;

namespace Sonora.Application.Library;

public sealed class ListLibraryTracksQueryValidator : AbstractValidator<ListLibraryTracksQuery>
{
    public ListLibraryTracksQueryValidator()
    {
        RuleFor(query => query.Limit).InclusiveBetween(1, 100);
    }
}
