using Sonora.Domain.Enums;

namespace Sonora.Domain.Entities;

public sealed class Feedback
{
    private Feedback(Guid userId, Guid trackId, FeedbackSignal signal, DateTimeOffset createdAt)
    {
        UserId = userId;
        TrackId = trackId;
        Signal = signal;
        CreatedAt = createdAt;
    }

    public Guid UserId { get; private set; }
    public Guid TrackId { get; private set; }
    public FeedbackSignal Signal { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Feedback Create(Guid userId, Guid trackId, FeedbackSignal signal)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        if (trackId == Guid.Empty)
        {
            throw new ArgumentException("Track id is required.", nameof(trackId));
        }

        if (!Enum.IsDefined(signal))
        {
            throw new ArgumentOutOfRangeException(nameof(signal));
        }

        return new Feedback(userId, trackId, signal, DateTimeOffset.UtcNow);
    }
}
