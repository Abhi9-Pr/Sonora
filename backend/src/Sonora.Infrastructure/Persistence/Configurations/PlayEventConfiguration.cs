using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence.Configurations;

public sealed class PlayEventConfiguration : IEntityTypeConfiguration<PlayEvent>
{
    public void Configure(EntityTypeBuilder<PlayEvent> builder)
    {
        builder.ToTable("play_events");
        builder.HasKey(playEvent => playEvent.Id);

        builder.Property(playEvent => playEvent.Id).HasColumnName("id");
        builder.Property(playEvent => playEvent.UserId).HasColumnName("user_id");
        builder.Property(playEvent => playEvent.TrackId).HasColumnName("track_id");
        builder.Property(playEvent => playEvent.SourceKey).HasColumnName("source_key").IsRequired();
        builder.Property(playEvent => playEvent.StartedAt).HasColumnName("started_at");
        builder.Property(playEvent => playEvent.PlayedMs).HasColumnName("played_ms");
        builder.Property(playEvent => playEvent.TrackMs).HasColumnName("track_ms");
        builder.Property(playEvent => playEvent.Skipped).HasColumnName("skipped");
        builder.Property(playEvent => playEvent.Context).HasColumnName("context").IsRequired();

        builder.Ignore(playEvent => playEvent.Completion);

        builder.HasIndex(playEvent => new { playEvent.UserId, playEvent.StartedAt })
            .IsDescending(false, true);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(playEvent => playEvent.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Track>()
            .WithMany()
            .HasForeignKey(playEvent => playEvent.TrackId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
