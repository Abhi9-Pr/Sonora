namespace Sonora.Domain.Entities;

public sealed class LibraryTrack
{
    private LibraryTrack(Guid id, Guid userId, Guid trackId, DateTimeOffset addedAt)
    {
        Id = id;
        UserId = userId;
        TrackId = trackId;
        AddedAt = addedAt;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid TrackId { get; private set; }
    public DateTimeOffset AddedAt { get; private set; }

    public static LibraryTrack Create(Guid userId, Guid trackId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        if (trackId == Guid.Empty)
        {
            throw new ArgumentException("Track id is required.", nameof(trackId));
        }

        return new LibraryTrack(Guid.NewGuid(), userId, trackId, DateTimeOffset.UtcNow);
    }
}
