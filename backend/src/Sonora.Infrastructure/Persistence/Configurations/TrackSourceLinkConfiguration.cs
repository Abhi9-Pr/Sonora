using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence.Configurations;

public sealed class TrackSourceLinkConfiguration : IEntityTypeConfiguration<TrackSourceLink>
{
    public void Configure(EntityTypeBuilder<TrackSourceLink> builder)
    {
        builder.ToTable("track_source_links");
        builder.HasKey(link => new { link.TrackId, link.SourceKey });

        builder.Property(link => link.TrackId).HasColumnName("track_id");
        builder.Property(link => link.SourceKey).HasColumnName("source_key").IsRequired();
        builder.Property(link => link.SourceTrackId).HasColumnName("source_track_id").IsRequired();
        builder.Property(link => link.IsAdFree).HasColumnName("is_ad_free");
        builder.Property(link => link.OfflineAllowed).HasColumnName("offline_allowed");
        builder.Property(link => link.Bitrate).HasColumnName("bitrate");
        builder.Property(link => link.MatchConfidence).HasColumnName("match_confidence");
        builder.Property(link => link.LastVerifiedAt).HasColumnName("last_verified_at");
    }
}
