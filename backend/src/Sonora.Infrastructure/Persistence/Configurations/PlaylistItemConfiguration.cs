using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence.Configurations;

public sealed class PlaylistItemConfiguration : IEntityTypeConfiguration<PlaylistItem>
{
    public void Configure(EntityTypeBuilder<PlaylistItem> builder)
    {
        builder.ToTable("playlist_items");
        builder.HasKey(item => new { item.PlaylistId, item.TrackId });

        builder.Property(item => item.PlaylistId).HasColumnName("playlist_id");
        builder.Property(item => item.TrackId).HasColumnName("track_id");
        builder.Property(item => item.Position).HasColumnName("position");
        builder.Property(item => item.AddedAt).HasColumnName("added_at");

        builder.HasOne<Track>()
            .WithMany()
            .HasForeignKey(item => item.TrackId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(item => new { item.PlaylistId, item.Position }).IsUnique();
    }
}
