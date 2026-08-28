namespace Sonora.Domain.Entities;

public sealed class PlayEvent
{
    private PlayEvent(
        Guid id,
        Guid userId,
        Guid trackId,
        string sourceKey,
        DateTimeOffset startedAt,
        int playedMs,
        int trackMs,
        bool skipped,
        string context)
    {
        Id = id;
        UserId = userId;
        TrackId = trackId;
        SourceKey = sourceKey;
        StartedAt = startedAt;
        PlayedMs = playedMs;
        TrackMs = trackMs;
        Skipped = skipped;
        Context = context;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid TrackId { get; private set; }
    public string SourceKey { get; private set; }
    public DateTimeOffset StartedAt { get; private set; }
    public int PlayedMs { get; private set; }
    public int TrackMs { get; private set; }
    public bool Skipped { get; private set; }
    public string Context { get; private set; }

    public double Completion =>
        TrackMs <= 0 ? 0d : Math.Clamp(PlayedMs / (double)TrackMs, 0d, 1d);

    public static PlayEvent Create(
        Guid userId,
        Guid trackId,
        string sourceKey,
        int playedMs,
        int trackMs,
        bool skipped,
        string context,
        DateTimeOffset? startedAt = null)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        if (trackId == Guid.Empty)
        {
            throw new ArgumentException("Track id is required.", nameof(trackId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(sourceKey);
        ArgumentException.ThrowIfNullOrWhiteSpace(context);

        if (playedMs < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(playedMs));
        }

        if (trackMs < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(trackMs));
        }

        return new PlayEvent(
            Guid.NewGuid(),
            userId,
            trackId,
            sourceKey.Trim(),
            startedAt ?? DateTimeOffset.UtcNow,
            playedMs,
            trackMs,
            skipped,
            context.Trim());
    }
}
