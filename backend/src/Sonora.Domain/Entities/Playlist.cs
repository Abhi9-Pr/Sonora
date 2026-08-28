namespace Sonora.Domain.Entities;

public sealed class Playlist
{
    private readonly List<PlaylistItem> _items = [];

    private Playlist(
        Guid id,
        Guid userId,
        string name,
        string? description,
        bool isSmart,
        string? smartRulesJson,
        string? importedFrom,
        string? externalId,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        Id = id;
        UserId = userId;
        Name = name;
        Description = description;
        IsSmart = isSmart;
        SmartRulesJson = smartRulesJson;
        ImportedFrom = importedFrom;
        ExternalId = externalId;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public bool IsSmart { get; private set; }
    public string? SmartRulesJson { get; private set; }
    public string? ImportedFrom { get; private set; }
    public string? ExternalId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public IReadOnlyCollection<PlaylistItem> Items => _items.AsReadOnly();

    public static Playlist Create(
        Guid userId,
        string name,
        string? description = null,
        bool isSmart = false,
        string? smartRulesJson = null,
        string? importedFrom = null,
        string? externalId = null)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id is required.", nameof(userId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (isSmart && string.IsNullOrWhiteSpace(smartRulesJson))
        {
            throw new ArgumentException("Smart playlists require rules.", nameof(smartRulesJson));
        }

        var now = DateTimeOffset.UtcNow;
        return new Playlist(
            Guid.NewGuid(),
            userId,
            name.Trim(),
            NormalizeOptional(description),
            isSmart,
            NormalizeOptional(smartRulesJson),
            NormalizeOptional(importedFrom),
            NormalizeOptional(externalId),
            now,
            now);
    }

    public PlaylistItem AddTrack(Guid trackId)
    {
        var item = PlaylistItem.Create(Id, trackId, _items.Count);
        _items.Add(item);
        Touch();
        return item;
    }

    private void Touch() => UpdatedAt = DateTimeOffset.UtcNow;

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
