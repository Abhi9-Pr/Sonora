using Sonora.Application.Auth;
using Sonora.Application.Common.Exceptions;
using Sonora.Application.Library;
using Sonora.Application.Search;
using Sonora.Domain.Entities;
using Xunit;

namespace Sonora.Application.Tests;

public sealed class LibraryHandlerTests
{
    [Fact]
    public async Task Like_is_idempotent()
    {
        var fixture = new Fixture();
        var trackId = fixture.Tracks.Known[0];

        await fixture.Like.Handle(new LikeTrackCommand(trackId), CancellationToken.None);
        await fixture.Like.Handle(new LikeTrackCommand(trackId), CancellationToken.None);

        Assert.Single(fixture.Library.Items);
        Assert.Equal(trackId, fixture.Library.Items[0].TrackId);
    }

    [Fact]
    public async Task Like_unknown_track_returns_404()
    {
        var fixture = new Fixture();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            fixture.Like.Handle(new LikeTrackCommand(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task List_uses_keyset_order()
    {
        var fixture = new Fixture();
        foreach (var trackId in fixture.Tracks.Known)
        {
            await fixture.Like.Handle(new LikeTrackCommand(trackId), CancellationToken.None);
        }

        var first = await fixture.List.Handle(new ListLibraryTracksQuery(null, 2), CancellationToken.None);
        Assert.Equal(2, first.Items.Count);
        Assert.NotNull(first.NextCursor);

        var second = await fixture.List.Handle(new ListLibraryTracksQuery(first.NextCursor, 2), CancellationToken.None);
        Assert.Single(second.Items);
        Assert.Null(second.NextCursor);
        Assert.DoesNotContain(second.Items[0].Track.TrackId, first.Items.Select(item => item.Track.TrackId));
    }

    private sealed class Fixture
    {
        public Fixture()
        {
            var user = new FakeUser();
            Library = new InMemoryLibraryRepository();
            Tracks = new InMemoryTracks();
            Like = new LikeTrackHandler(user, Library, Tracks);
            List = new ListLibraryTracksHandler(user, Library, Tracks);
        }

        public InMemoryLibraryRepository Library { get; }
        public InMemoryTracks Tracks { get; }
        public LikeTrackHandler Like { get; }
        public ListLibraryTracksHandler List { get; }
    }

    private sealed class FakeUser : ICurrentUser
    {
        public bool IsAuthenticated => true;

        public Guid UserId { get; } = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        public string Email => "ada@example.com";

        public string Name => "Ada";
    }

    private sealed class InMemoryLibraryRepository : ILibraryRepository
    {
        public List<LibraryTrack> Items { get; } = [];

        public Task<LibraryTrack?> FindAsync(Guid userId, Guid trackId, CancellationToken cancellationToken) =>
            Task.FromResult(Items.FirstOrDefault(item => item.UserId == userId && item.TrackId == trackId));

        public Task AddAsync(LibraryTrack item, CancellationToken cancellationToken)
        {
            Items.Add(item);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(LibraryTrack item, CancellationToken cancellationToken)
        {
            Items.Remove(item);
            return Task.CompletedTask;
        }

        public Task<(IReadOnlyList<LibraryTrack> Items, bool HasMore)> ListAsync(
            Guid userId,
            DateTimeOffset? cursorAddedAt,
            Guid? cursorId,
            int limit,
            CancellationToken cancellationToken)
        {
            var query = Items.Where(item => item.UserId == userId);
            if (cursorAddedAt is { } addedAt && cursorId is { } id)
            {
                query = query.Where(item =>
                    item.AddedAt < addedAt || (item.AddedAt == addedAt && item.Id.CompareTo(id) < 0));
            }

            var page = query
                .OrderByDescending(item => item.AddedAt)
                .ThenByDescending(item => item.Id)
                .Take(limit + 1)
                .ToList();
            var hasMore = page.Count > limit;
            if (hasMore)
            {
                page.RemoveAt(page.Count - 1);
            }

            return Task.FromResult<(IReadOnlyList<LibraryTrack>, bool)>((page, hasMore));
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class InMemoryTracks : ITrackReadRepository
    {
        public IReadOnlyList<Guid> Known { get; } =
        [
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Guid.Parse("33333333-3333-3333-3333-333333333333")
        ];

        public Task<bool> ExistsAsync(Guid trackId, CancellationToken cancellationToken) =>
            Task.FromResult(Known.Contains(trackId));

        public Task<IReadOnlyDictionary<Guid, SearchTrackDto>> GetDtosAsync(
            IReadOnlyCollection<Guid> trackIds,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyDictionary<Guid, SearchTrackDto>>(
                trackIds.Where(Known.Contains).ToDictionary(
                    id => id,
                    id => new SearchTrackDto(id, "t", ["a"], 1, null, [], "test")));
    }
}
