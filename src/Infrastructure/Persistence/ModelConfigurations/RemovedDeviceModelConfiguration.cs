using Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.ModelConfigurations;

public sealed class RemovedDeviceModelConfiguration : BaseModelConfiguration<RemovedDevice>
{
    public override void Configure(EntityTypeBuilder<RemovedDevice> builder)
    {
        builder.ToTable("removed_device");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .ValueGeneratedNever()
            .HasColumnName("id");

        base.Configure(builder);
    }
}
