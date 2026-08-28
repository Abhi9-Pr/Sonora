using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sonora.Domain.Entities;

namespace Sonora.Infrastructure.Persistence.Configurations;

public sealed class PlaylistConfiguration : IEntityTypeConfiguration<Playlist>
{
    public void Configure(EntityTypeBuilder<Playlist> builder)
    {
        builder.ToTable("playlists");
        builder.HasKey(playlist => playlist.Id);

        builder.Property(playlist => playlist.Id).HasColumnName("id");
        builder.Property(playlist => playlist.UserId).HasColumnName("user_id");
        builder.Property(playlist => playlist.Name).HasColumnName("name").IsRequired();
        builder.Property(playlist => playlist.Description).HasColumnName("description");
        builder.Property(playlist => playlist.IsSmart).HasColumnName("is_smart");
        builder.Property(playlist => playlist.SmartRulesJson).HasColumnName("smart_rules_json");
        builder.Property(playlist => playlist.ImportedFrom).HasColumnName("imported_from");
        builder.Property(playlist => playlist.ExternalId).HasColumnName("external_id");
        builder.Property(playlist => playlist.CreatedAt).HasColumnName("created_at");
        builder.Property(playlist => playlist.UpdatedAt).HasColumnName("updated_at");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(playlist => playlist.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(playlist => playlist.Items)
            .WithOne()
            .HasForeignKey(item => item.PlaylistId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(playlist => playlist.Items)
            .HasField("_items")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
