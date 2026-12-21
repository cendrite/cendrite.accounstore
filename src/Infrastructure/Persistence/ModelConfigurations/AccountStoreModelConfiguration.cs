using Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.ModelConfigurations;

public sealed class AccountStoreModelConfiguration : BaseModelConfiguration<AccountStore>
{
    public override void Configure(EntityTypeBuilder<AccountStore> builder)
    {
        builder.ToTable("account_store");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .ValueGeneratedNever()
            .HasColumnName("id");

        builder.Property(s => s.Version)
            .HasColumnName("version")
            .IsConcurrencyToken()
            .IsRequired();

        builder.Property(s => s.Ciphertext)
            .HasColumnName("ciphertext")
            .IsRequired();

        builder.Property(s => s.RecoveryBox)
            .HasColumnName("recovery_box")
            .HasMaxLength(AccountStore.MaxRecoveryBoxLength)
            .IsRequired();

        base.Configure(builder);
    }
}
