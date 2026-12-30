using Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.ModelConfigurations;

public sealed class ProfileModelConfiguration : BaseModelConfiguration<Profile>
{
    public override void Configure(EntityTypeBuilder<Profile> builder)
    {
        builder.ToTable("profile");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever()
            .HasColumnName("id");

        builder.Property(p => p.Version)
            .HasColumnName("version")
            .HasMaxLength(Profile.VersionLength)
            .IsRequired();

        builder.HasIndex(p => p.Version)
            .HasDatabaseName("idx_profile_version")
            .IsUnique();

        builder.Property(p => p.Ciphertext)
            .HasColumnName("ciphertext")
            .IsRequired();

        builder.Property(p => p.Avatar)
            .HasColumnName("avatar");

        builder.Property(p => p.ContentTag)
            .HasColumnName("content_tag")
            .HasMaxLength(Profile.ContentTagLength)
            .IsRequired();

        base.Configure(builder);
    }
}
