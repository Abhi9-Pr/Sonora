using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence.Configurations;

public sealed class ArtistConfiguration : IEntityTypeConfiguration<Artist>
{
    public void Configure(EntityTypeBuilder<Artist> builder)
    {
        builder.ToTable("artists");
        builder.HasKey(artist => artist.Id);

        builder.Property(artist => artist.Id).HasColumnName("id");
        builder.Property(artist => artist.MbArtistId).HasColumnName("mb_artist_id");
        builder.Property(artist => artist.Name).HasColumnName("name").IsRequired();
        builder.Property(artist => artist.NameNorm).HasColumnName("name_norm").IsRequired();
        builder.Property(artist => artist.ImageUrl).HasColumnName("image_url");
    }
}
