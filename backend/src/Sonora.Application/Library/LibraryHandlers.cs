using System.Globalization;
using System.Text;
using MediatR;
using Sonora.Application.Auth;
using Sonora.Application.Common.Exceptions;
using Sonora.Domain.Entities;

namespace Sonora.Application.Library;

public sealed class ListLibraryTracksHandler : IRequestHandler<ListLibraryTracksQuery, LibraryPageDto>
{
    private readonly ICurrentUser _user;
    private readonly ILibraryRepository _library;
    private readonly ITrackReadRepository _tracks;

    public ListLibraryTracksHandler(ICurrentUser user, ILibraryRepository library, ITrackReadRepository tracks)
    {
        _user = user;
        _library = library;
        _tracks = tracks;
    }

    public async Task<LibraryPageDto> Handle(ListLibraryTracksQuery request, CancellationToken cancellationToken)
    {
        var (cursorAddedAt, cursorId) = LibraryCursor.Parse(request.Cursor);
        var (rows, hasMore) = await _library
            .ListAsync(_user.UserId, cursorAddedAt, cursorId, request.Limit, cancellationToken)
            .ConfigureAwait(false);

        var dtos = await _tracks
            .GetDtosAsync(rows.Select(row => row.TrackId).ToArray(), cancellationToken)
            .ConfigureAwait(false);

        var items = new List<LibraryItemDto>(rows.Count);
        foreach (var row in rows)
        {
            if (!dtos.TryGetValue(row.TrackId, out var track))
            {
                continue;
            }

            items.Add(new LibraryItemDto(row.Id, row.AddedAt, track));
        }

        string? nextCursor = null;
        if (hasMore && rows.Count > 0)
        {
            var last = rows[^1];
            nextCursor = LibraryCursor.Encode(last.AddedAt, last.Id);
        }

        return new LibraryPageDto(items, nextCursor);
    }
}

public sealed class LikeTrackHandler : IRequestHandler<LikeTrackCommand, Unit>
{
    private readonly ICurrentUser _user;
    private readonly ILibraryRepository _library;
    private readonly ITrackReadRepository _tracks;

    public LikeTrackHandler(ICurrentUser user, ILibraryRepository library, ITrackReadRepository tracks)
    {
        _user = user;
        _library = library;
        _tracks = tracks;
    }

    public async Task<Unit> Handle(LikeTrackCommand request, CancellationToken cancellationToken)
    {
        if (!await _tracks.ExistsAsync(request.TrackId, cancellationToken).ConfigureAwait(false))
        {
            throw new NotFoundException("Track was not found.");
        }

        var existing = await _library
            .FindAsync(_user.UserId, request.TrackId, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
        {
            return Unit.Value;
        }

        await _library.AddAsync(LibraryTrack.Create(_user.UserId, request.TrackId), cancellationToken)
            .ConfigureAwait(false);
        await _library.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

public sealed class UnlikeTrackHandler : IRequestHandler<UnlikeTrackCommand, Unit>
{
    private readonly ICurrentUser _user;
    private readonly ILibraryRepository _library;

    public UnlikeTrackHandler(ICurrentUser user, ILibraryRepository library)
    {
        _user = user;
        _library = library;
    }

    public async Task<Unit> Handle(UnlikeTrackCommand request, CancellationToken cancellationToken)
    {
        var existing = await _library
            .FindAsync(_user.UserId, request.TrackId, cancellationToken)
            .ConfigureAwait(false);
        if (existing is null)
        {
            return Unit.Value;
        }

        await _library.RemoveAsync(existing, cancellationToken).ConfigureAwait(false);
        await _library.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}

public static class LibraryCursor
{
    public static string Encode(DateTimeOffset addedAt, Guid id)
    {
        var payload = $"{addedAt.UtcTicks.ToString(CultureInfo.InvariantCulture)}:{id:N}";
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(payload));
    }

    public static (DateTimeOffset? AddedAt, Guid? Id) Parse(string? cursor)
    {
        if (string.IsNullOrWhiteSpace(cursor))
        {
            return (null, null);
        }

        try
        {
            var payload = Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
            var parts = payload.Split(':', 2);
            if (parts.Length != 2
                || !long.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var ticks)
                || !Guid.TryParseExact(parts[1], "N", out var id))
            {
                throw new ValidationException("Cursor is invalid.");
            }

            return (new DateTimeOffset(ticks, TimeSpan.Zero), id);
        }
        catch (FormatException)
        {
            throw new ValidationException("Cursor is invalid.");
        }
    }
}
