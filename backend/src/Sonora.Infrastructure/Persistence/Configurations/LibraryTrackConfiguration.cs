using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence.Configurations;

public sealed class LibraryTrackConfiguration : IEntityTypeConfiguration<LibraryTrack>
{
    public void Configure(EntityTypeBuilder<LibraryTrack> builder)
    {
        builder.ToTable("library_tracks");
        builder.HasKey(item => item.Id);

        builder.Property(item => item.Id).HasColumnName("id");
        builder.Property(item => item.UserId).HasColumnName("user_id");
        builder.Property(item => item.TrackId).HasColumnName("track_id");
        builder.Property(item => item.AddedAt).HasColumnName("added_at");

        builder.HasIndex(item => new { item.UserId, item.TrackId }).IsUnique();
        builder.HasIndex(item => new { item.UserId, item.AddedAt, item.Id });

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(item => item.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Track>()
            .WithMany()
            .HasForeignKey(item => item.TrackId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
