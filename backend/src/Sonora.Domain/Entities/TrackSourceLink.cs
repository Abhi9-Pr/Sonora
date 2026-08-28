namespace Sonora.Domain.Entities;

public sealed class TrackSourceLink
{
    private TrackSourceLink(
        Guid trackId,
        string sourceKey,
        string sourceTrackId,
        bool isAdFree,
        bool offlineAllowed,
        int? bitrate,
        double matchConfidence,
        DateTimeOffset? lastVerifiedAt)
    {
        TrackId = trackId;
        SourceKey = sourceKey;
        SourceTrackId = sourceTrackId;
        IsAdFree = isAdFree;
        OfflineAllowed = offlineAllowed;
        Bitrate = bitrate;
        MatchConfidence = matchConfidence;
        LastVerifiedAt = lastVerifiedAt;
    }

    public Guid TrackId { get; private set; }
    public string SourceKey { get; private set; }
    public string SourceTrackId { get; private set; }
    public bool IsAdFree { get; private set; }
    public bool OfflineAllowed { get; private set; }
    public int? Bitrate { get; private set; }
    public double MatchConfidence { get; private set; }
    public DateTimeOffset? LastVerifiedAt { get; private set; }

    public static TrackSourceLink Create(
        Guid trackId,
        string sourceKey,
        string sourceTrackId,
        bool isAdFree,
        bool offlineAllowed,
        double matchConfidence,
        int? bitrate = null,
        DateTimeOffset? lastVerifiedAt = null)
    {
        if (trackId == Guid.Empty)
        {
            throw new ArgumentException("Track id is required.", nameof(trackId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(sourceKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceTrackId);

        if (matchConfidence is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(matchConfidence), "Match confidence must be between 0 and 1.");
        }

        if (bitrate is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bitrate));
        }

        return new TrackSourceLink(
            trackId,
            sourceKey.Trim(),
            sourceTrackId.Trim(),
            isAdFree,
            offlineAllowed,
            bitrate,
            matchConfidence,
            lastVerifiedAt);
    }
}
