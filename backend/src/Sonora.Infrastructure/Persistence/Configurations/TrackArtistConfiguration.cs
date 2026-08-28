using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence.Configurations;

public sealed class TrackArtistConfiguration : IEntityTypeConfiguration<TrackArtist>
{
    public void Configure(EntityTypeBuilder<TrackArtist> builder)
    {
        builder.ToTable("track_artists");
        builder.HasKey(link => new { link.TrackId, link.ArtistId, link.Role });

        builder.Property(link => link.TrackId).HasColumnName("track_id");
        builder.Property(link => link.ArtistId).HasColumnName("artist_id");
        builder.Property(link => link.Role).HasColumnName("role");

        builder.HasOne<Artist>()
            .WithMany()
            .HasForeignKey(link => link.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
