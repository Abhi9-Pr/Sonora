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

    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        Touch();
    }

    public void SetDescription(string? description)
    {
        Description = NormalizeOptional(description);
        Touch();
    }

    public PlaylistItem AddTrack(Guid trackId) =>
        AddTracks([trackId], position: null).FirstOrDefault()
        ?? _items.First(item => item.TrackId == trackId);

    public IReadOnlyList<PlaylistItem> AddTracks(IReadOnlyList<Guid> trackIds, int? position)
    {
        var existing = _items.Select(item => item.TrackId).ToHashSet();
        var added = new List<PlaylistItem>();
        foreach (var trackId in trackIds)
        {
            if (!existing.Add(trackId))
            {
                continue;
            }

            added.Add(PlaylistItem.Create(Id, trackId, 0));
        }

        if (added.Count == 0)
        {
            return added;
        }

        var ordered = OrderedItems();
        var insertAt = position ?? ordered.Count;
        if (insertAt < 0 || insertAt > ordered.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(position));
        }

        ordered.InsertRange(insertAt, added);
        _items.AddRange(added);
        Compact(ordered);
        return added;
    }

    public void RemoveTracks(IReadOnlyList<Guid> trackIds)
    {
        var remove = trackIds.ToHashSet();
        var removed = _items.RemoveAll(item => remove.Contains(item.TrackId));
        if (removed == 0)
        {
            return;
        }

        Compact(OrderedItems());
    }

    public void Reorder(int from, int to)
    {
        var ordered = OrderedItems();
        if (from < 0 || to < 0 || from >= ordered.Count || to >= ordered.Count)
        {
            throw new ArgumentOutOfRangeException(from < 0 || from >= ordered.Count ? nameof(from) : nameof(to));
        }

        if (from == to)
        {
            return;
        }

        var moved = ordered[from];
        ordered.RemoveAt(from);
        ordered.Insert(to, moved);
        Compact(ordered);
    }

    private List<PlaylistItem> OrderedItems() =>
        _items.OrderBy(item => item.Position).ThenBy(item => item.AddedAt).ToList();

    private void Compact(List<PlaylistItem> ordered)
    {
        for (var index = 0; index < ordered.Count; index++)
        {
            ordered[index].SetPosition(index);
        }

        Touch();
    }

    private void Touch() => UpdatedAt = DateTimeOffset.UtcNow;

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
