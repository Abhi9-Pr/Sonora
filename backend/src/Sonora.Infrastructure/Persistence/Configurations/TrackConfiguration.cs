using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Pgvector;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence.Configurations;

public sealed class TrackConfiguration : IEntityTypeConfiguration<Track>
{
    private static readonly ValueComparer<float[]?> VectorComparer = new(
        (left, right) =>
            ReferenceEquals(left, right)
            || (left != null && right != null && left.SequenceEqual(right)),
        value => value == null ? 0 : value.Aggregate(0, HashCode.Combine),
        value => value == null ? null : value.ToArray());

    public void Configure(EntityTypeBuilder<Track> builder)
    {
        builder.ToTable("tracks");
        builder.HasKey(track => track.Id);

        builder.Property(track => track.Id).HasColumnName("id");
        builder.Property(track => track.MbRecordingId).HasColumnName("mb_recording_id");
        builder.Property(track => track.Isrc).HasColumnName("isrc");
        builder.Property(track => track.Title).HasColumnName("title").IsRequired();
        builder.Property(track => track.TitleNorm).HasColumnName("title_norm").IsRequired();
        builder.Property(track => track.DurationMs).HasColumnName("duration_ms");
        builder.Property(track => track.ArtworkUrl).HasColumnName("artwork_url");
        builder.Property(track => track.ReleaseYear).HasColumnName("release_year");
        builder.Property(track => track.CreatedAt).HasColumnName("created_at");

        builder.Property(track => track.FeatureVector)
            .HasColumnName("feature_vector")
            .HasColumnType("vector(64)")
            .HasConversion(new NullableVectorConverter(), VectorComparer);

        builder.Property(track => track.TagVector)
            .HasColumnName("tag_vector")
            .HasColumnType("vector(128)")
            .HasConversion(new NullableVectorConverter(), VectorComparer);

        builder.HasIndex(track => track.MbRecordingId)
            .IsUnique()
            .HasFilter("mb_recording_id IS NOT NULL");

        builder.HasIndex(track => track.Isrc)
            .HasFilter("isrc IS NOT NULL");

        builder.HasIndex(track => track.TitleNorm)
            .HasMethod("gin")
            .HasOperators("gin_trgm_ops");

        builder.HasIndex(track => track.FeatureVector)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops");

        builder.HasMany(track => track.TrackArtists)
            .WithOne()
            .HasForeignKey(link => link.TrackId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(track => track.SourceLinks)
            .WithOne()
            .HasForeignKey(link => link.TrackId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(track => track.TrackArtists)
            .HasField("_trackArtists")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Navigation(track => track.SourceLinks)
            .HasField("_sourceLinks")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }

    private sealed class NullableVectorConverter : ValueConverter<float[]?, Vector?>
    {
        public NullableVectorConverter()
            : base(
                value => value == null ? null : new Vector(value),
                vector => vector == null ? null : vector.ToArray())
        {
        }
    }
}
