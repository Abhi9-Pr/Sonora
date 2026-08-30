using Microsoft.EntityFrameworkCore;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence;

public sealed class SonoraDbContext : DbContext
{
    public SonoraDbContext(DbContextOptions<SonoraDbContext> options)
        : base(options)
    {
    }

    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Artist> Artists => Set<Artist>();
    public DbSet<TrackArtist> TrackArtists => Set<TrackArtist>();
    public DbSet<TrackSourceLink> TrackSourceLinks => Set<TrackSourceLink>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<LibraryTrack> LibraryTracks => Set<LibraryTrack>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<PlaylistItem> PlaylistItems => Set<PlaylistItem>();
    public DbSet<PlayEvent> PlayEvents => Set<PlayEvent>();
    public DbSet<Feedback> Feedback => Set<Feedback>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresExtension("vector");
        modelBuilder.HasPostgresExtension("pg_trgm");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SonoraDbContext).Assembly);
    }
}
