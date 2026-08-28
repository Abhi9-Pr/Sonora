using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence.Configurations;

public sealed class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
{
    public void Configure(EntityTypeBuilder<Feedback> builder)
    {
        builder.ToTable("feedback");
        builder.HasKey(feedback => new { feedback.UserId, feedback.TrackId, feedback.CreatedAt });

        builder.Property(feedback => feedback.UserId).HasColumnName("user_id");
        builder.Property(feedback => feedback.TrackId).HasColumnName("track_id");
        builder.Property(feedback => feedback.Signal).HasColumnName("signal");
        builder.Property(feedback => feedback.CreatedAt).HasColumnName("created_at");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(feedback => feedback.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Track>()
            .WithMany()
            .HasForeignKey(feedback => feedback.TrackId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
