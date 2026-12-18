using Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.ModelConfigurations;

public abstract class BaseModelConfiguration<TModel> : IEntityTypeConfiguration<TModel> where TModel : Entity
{
    public virtual void Configure(EntityTypeBuilder<TModel> builder)
    {
        builder.Property(x => x.Created)
            .IsRequired()
            .HasColumnName("created");

        builder.Property(x => x.Updated)
            .HasColumnName("updated");
    }
}
