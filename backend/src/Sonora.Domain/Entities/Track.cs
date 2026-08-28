using Sonora.Domain.Enums;

namespace Sonora.Domain.Entities;

public sealed class Track
{
    private readonly List<TrackArtist> _trackArtists = [];
    private readonly List<TrackSourceLink> _sourceLinks = [];

    private Track(
        Guid id,
        string title,
        string titleNorm,
        string? mbRecordingId,
        string? isrc,
        int? durationMs,
        string? artworkUrl,
        int? releaseYear,
        DateTimeOffset createdAt,
        float[]? featureVector,
        float[]? tagVector)
    {
        Id = id;
        Title = title;
        TitleNorm = titleNorm;
        MbRecordingId = mbRecordingId;
        Isrc = isrc;
        DurationMs = durationMs;
        ArtworkUrl = artworkUrl;
        ReleaseYear = releaseYear;
        CreatedAt = createdAt;
        FeatureVector = featureVector;
        TagVector = tagVector;
    }

    public Guid Id { get; private set; }
    public string? MbRecordingId { get; private set; }
    public string? Isrc { get; private set; }
    public string Title { get; private set; }
    public string TitleNorm { get; private set; }
    public int? DurationMs { get; private set; }
    public string? ArtworkUrl { get; private set; }
    public int? ReleaseYear { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public float[]? FeatureVector { get; private set; }
    public float[]? TagVector { get; private set; }
    public IReadOnlyCollection<TrackArtist> TrackArtists => _trackArtists.AsReadOnly();
    public IReadOnlyCollection<TrackSourceLink> SourceLinks => _sourceLinks.AsReadOnly();

    public static Track Create(
        string title,
        string? mbRecordingId = null,
        string? isrc = null,
        int? durationMs = null,
        string? artworkUrl = null,
        int? releaseYear = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        if (durationMs is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(durationMs));
        }

        if (releaseYear is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(releaseYear));
        }

        var trimmedTitle = title.Trim();
        return new Track(
            Guid.NewGuid(),
            trimmedTitle,
            TextNormalizer.Normalize(trimmedTitle),
            NormalizeOptional(mbRecordingId),
            NormalizeOptional(isrc)?.ToUpperInvariant(),
            durationMs,
            NormalizeOptional(artworkUrl),
            releaseYear,
            DateTimeOffset.UtcNow,
            featureVector: null,
            tagVector: null);
    }

    public TrackArtist AddArtist(Guid artistId, ArtistRole role)
    {
        var link = TrackArtist.Create(Id, artistId, role);
        _trackArtists.Add(link);
        return link;
    }

    public TrackSourceLink AddSourceLink(
        string sourceKey,
        string sourceTrackId,
        bool isAdFree,
        bool offlineAllowed,
        double matchConfidence,
        int? bitrate = null,
        DateTimeOffset? lastVerifiedAt = null)
    {
        var link = TrackSourceLink.Create(
            Id,
            sourceKey,
            sourceTrackId,
            isAdFree,
            offlineAllowed,
            matchConfidence,
            bitrate,
            lastVerifiedAt);
        _sourceLinks.Add(link);
        return link;
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
