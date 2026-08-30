using Sonora.Application.Search;

namespace Sonora.Application.Library;

public sealed record LibraryItemDto(Guid Id, DateTimeOffset AddedAt, SearchTrackDto Track);

public sealed record LibraryPageDto(IReadOnlyList<LibraryItemDto> Items, string? NextCursor);
