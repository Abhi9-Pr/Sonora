using MediatR;

namespace Sonora.Application.Search;

public sealed record SearchTracksQuery(
    string Text,
    string[]? Sources,
    bool AdFreeOnly,
    int Limit,
    string[]? Types = null) : IRequest<SearchResultDto>;
