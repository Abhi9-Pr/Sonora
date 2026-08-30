using FluentValidation;

namespace Sonora.Application.Playlists;

public sealed class CreatePlaylistCommandValidator : AbstractValidator<CreatePlaylistCommand>
{
    public CreatePlaylistCommandValidator()
    {
        RuleFor(command => command.Name).NotEmpty().MaximumLength(200);
        RuleFor(command => command.Description).MaximumLength(2000).When(command => command.Description is not null);
    }
}

public sealed class PatchPlaylistCommandValidator : AbstractValidator<PatchPlaylistCommand>
{
    public PatchPlaylistCommandValidator()
    {
        RuleFor(command => command)
            .Must(command => command.Name is not null || command.Description is not null)
            .WithMessage("Provide a name or description to update.");
        RuleFor(command => command.Name).NotEmpty().MaximumLength(200).When(command => command.Name is not null);
        RuleFor(command => command.Description).MaximumLength(2000).When(command => command.Description is not null);
    }
}

public sealed class AddPlaylistItemsCommandValidator : AbstractValidator<AddPlaylistItemsCommand>
{
    public AddPlaylistItemsCommandValidator()
    {
        RuleFor(command => command.TrackIds).NotEmpty().Must(ids => ids.Count <= 100);
        RuleFor(command => command.Position).GreaterThanOrEqualTo(0).When(command => command.Position is not null);
    }
}

public sealed class RemovePlaylistItemsCommandValidator : AbstractValidator<RemovePlaylistItemsCommand>
{
    public RemovePlaylistItemsCommandValidator()
    {
        RuleFor(command => command.TrackIds).NotEmpty().Must(ids => ids.Count <= 100);
    }
}

public sealed class ReorderPlaylistItemsCommandValidator : AbstractValidator<ReorderPlaylistItemsCommand>
{
    public ReorderPlaylistItemsCommandValidator()
    {
        RuleFor(command => command.From).GreaterThanOrEqualTo(0);
        RuleFor(command => command.To).GreaterThanOrEqualTo(0);
    }
}
