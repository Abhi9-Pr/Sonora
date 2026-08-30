namespace Sonora.Domain.Entities;

public sealed class PlaylistItem
{
    private PlaylistItem(Guid playlistId, Guid trackId, int position, DateTimeOffset addedAt)
    {
        PlaylistId = playlistId;
        TrackId = trackId;
        Position = position;
        AddedAt = addedAt;
    }

    public Guid PlaylistId { get; private set; }
    public Guid TrackId { get; private set; }
    public int Position { get; private set; }
    public DateTimeOffset AddedAt { get; private set; }

    public void SetPosition(int position)
    {
        if (position < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(position));
        }

        Position = position;
    }

    public static PlaylistItem Create(Guid playlistId, Guid trackId, int position)
    {
        if (playlistId == Guid.Empty)
        {
            throw new ArgumentException("Playlist id is required.", nameof(playlistId));
        }

        if (trackId == Guid.Empty)
        {
            throw new ArgumentException("Track id is required.", nameof(trackId));
        }

        if (position < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(position));
        }

        return new PlaylistItem(playlistId, trackId, position, DateTimeOffset.UtcNow);
    }
}
