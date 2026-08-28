using Sonora.Domain.Enums;

namespace Sonora.Domain.Entities;

public sealed class TrackArtist
{
    private TrackArtist(Guid trackId, Guid artistId, ArtistRole role)
    {
        TrackId = trackId;
        ArtistId = artistId;
        Role = role;
    }

    public Guid TrackId { get; private set; }
    public Guid ArtistId { get; private set; }
    public ArtistRole Role { get; private set; }

    public static TrackArtist Create(Guid trackId, Guid artistId, ArtistRole role)
    {
        if (trackId == Guid.Empty)
        {
            throw new ArgumentException("Track id is required.", nameof(trackId));
        }

        if (artistId == Guid.Empty)
        {
            throw new ArgumentException("Artist id is required.", nameof(artistId));
        }

        if (!Enum.IsDefined(role))
        {
            throw new ArgumentOutOfRangeException(nameof(role));
        }

        return new TrackArtist(trackId, artistId, role);
    }
}
