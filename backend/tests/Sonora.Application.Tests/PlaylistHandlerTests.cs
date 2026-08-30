using Sonora.Application.Auth;
using Sonora.Application.Common.Exceptions;
using Sonora.Application.Library;
using Sonora.Application.Playlists;
using Sonora.Application.Search;
using Sonora.Domain.Entities;
using Xunit;

namespace Sonora.Application.Tests;

public sealed class PlaylistHandlerTests
{
    [Fact]
    public async Task Get_returns_404_for_another_users_playlist()
    {
        var fixture = new Fixture();
        var other = Playlist.Create(Guid.NewGuid(), "Not yours");
        fixture.Playlists.Items.Add(other);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            fixture.Get.Handle(new GetPlaylistQuery(other.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Patch_returns_404_for_another_users_playlist()
    {
        var fixture = new Fixture();
        var other = Playlist.Create(Guid.NewGuid(), "Not yours");
        fixture.Playlists.Items.Add(other);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            fixture.Patch.Handle(new PatchPlaylistCommand(other.Id, "Hacked", null), CancellationToken.None));
    }

    [Fact]
    public async Task Add_existing_track_is_idempotent()
    {
        var fixture = new Fixture();
        var created = await fixture.Create.Handle(new CreatePlaylistCommand("Mix", null), CancellationToken.None);
        var trackId = fixture.Tracks.Known[0];

        var first = await fixture.AddItems.Handle(
            new AddPlaylistItemsCommand(created.Id, [trackId], null),
            CancellationToken.None);
        var second = await fixture.AddItems.Handle(
            new AddPlaylistItemsCommand(created.Id, [trackId], null),
            CancellationToken.None);

        Assert.Single(first.Items);
        Assert.Single(second.Items);
        Assert.Equal(trackId, second.Items[0].TrackId);
        Assert.Equal(0, second.Items[0].Position);
        Assert.Single(fixture.Playlists.Items.Single(playlist => playlist.Id == created.Id).Items);
    }

    [Fact]
    public async Task Reorder_moves_item_and_keeps_positions_contiguous()
    {
        var fixture = new Fixture();
        var created = await fixture.Create.Handle(new CreatePlaylistCommand("Mix", null), CancellationToken.None);
        await fixture.AddItems.Handle(
            new AddPlaylistItemsCommand(created.Id, fixture.Tracks.Known, null),
            CancellationToken.None);

        var reordered = await fixture.Reorder.Handle(
            new ReorderPlaylistItemsCommand(created.Id, 0, 2),
            CancellationToken.None);

        Assert.Equal(
            new[] { fixture.Tracks.Known[1], fixture.Tracks.Known[2], fixture.Tracks.Known[0] },
            reordered.Items.Select(item => item.TrackId).ToArray());
        Assert.Equal(new[] { 0, 1, 2 }, reordered.Items.Select(item => item.Position).ToArray());
    }

    [Fact]
    public async Task Reorder_returns_404_for_another_users_playlist()
    {
        var fixture = new Fixture();
        var other = Playlist.Create(Guid.NewGuid(), "Not yours");
        other.AddTracks(fixture.Tracks.Known.Take(2).ToArray(), null);
        fixture.Playlists.Items.Add(other);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            fixture.Reorder.Handle(new ReorderPlaylistItemsCommand(other.Id, 0, 1), CancellationToken.None));
    }

    private sealed class Fixture
    {
        public Fixture()
        {
            var user = new FakeCurrentUser();
            Playlists = new InMemoryPlaylistRepository();
            Tracks = new InMemoryTrackReadRepository();
            Create = new CreatePlaylistHandler(user, Playlists, Tracks);
            Get = new GetPlaylistHandler(user, Playlists, Tracks);
            Patch = new PatchPlaylistHandler(user, Playlists, Tracks);
            AddItems = new AddPlaylistItemsHandler(user, Playlists, Tracks);
            Reorder = new ReorderPlaylistItemsHandler(user, Playlists, Tracks);
        }

        public InMemoryPlaylistRepository Playlists { get; }
        public InMemoryTrackReadRepository Tracks { get; }
        public CreatePlaylistHandler Create { get; }
        public GetPlaylistHandler Get { get; }
        public PatchPlaylistHandler Patch { get; }
        public AddPlaylistItemsHandler AddItems { get; }
        public ReorderPlaylistItemsHandler Reorder { get; }
    }

    private sealed class FakeCurrentUser : ICurrentUser
    {
        public bool IsAuthenticated => true;

        public Guid UserId { get; } = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

        public string Email => "ada@example.com";

        public string Name => "Ada";
    }

    private sealed class InMemoryPlaylistRepository : IPlaylistRepository
    {
        public List<Playlist> Items { get; } = [];

        public Task<Playlist?> FindOwnedAsync(Guid userId, Guid playlistId, CancellationToken cancellationToken) =>
            Task.FromResult(Items.FirstOrDefault(playlist => playlist.Id == playlistId && playlist.UserId == userId));

        public Task<IReadOnlyList<Playlist>> ListOwnedAsync(Guid userId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Playlist>>(Items.Where(playlist => playlist.UserId == userId).ToArray());

        public Task<IReadOnlyDictionary<Guid, int>> CountItemsAsync(
            IReadOnlyCollection<Guid> playlistIds,
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyDictionary<Guid, int>>(
                Items.Where(playlist => playlistIds.Contains(playlist.Id))
                    .ToDictionary(playlist => playlist.Id, playlist => playlist.Items.Count));

        public Task AddAsync(Playlist playlist, CancellationToken cancellationToken)
        {
            Items.Add(playlist);
            return Task.CompletedTask;
        }

        public Task RemoveAsync(Playlist playlist, CancellationToken cancellationToken)
        {
            Items.Remove(playlist);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> work, CancellationToken cancellationToken)
        {
            await work(cancellationToken).ConfigureAwait(false);
        }
    }

    private sealed class InMemoryTrackReadRepository : ITrackReadRepository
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
            CancellationToken cancellationToken)
        {
            IReadOnlyDictionary<Guid, SearchTrackDto> dtos = trackIds
                .Where(Known.Contains)
                .ToDictionary(
                    id => id,
                    id => new SearchTrackDto(id, id.ToString("N")[..8], ["Artist"], 1000, null, [], "test"));
            return Task.FromResult(dtos);
        }
    }
}
