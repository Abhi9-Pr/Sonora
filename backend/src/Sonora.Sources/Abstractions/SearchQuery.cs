namespace Sonora.Sources.Abstractions;

public sealed record SearchQuery(
    string Text,
    IReadOnlyList<string> Types,
    int Limit,
    string? Market);
