using DataCat.Core.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataCat.Adapters.Infrastructure.Modules.Pgsql.Configurations;

public abstract class AggregateRootConfiguration<T> : IEntityTypeConfiguration<T> where T : AggregateRoot
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.CorrelationId).HasMaxLength(30);

        builder.Property(x => x.IsDeleted).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.CreatedAt).IsRequired().HasDefaultValue(DateTime.UtcNow);
        builder.Property(x => x.UpdatedAt).HasDefaultValue(DateTime.UtcNow);
        builder.Property(x => x.DeletedAt).IsRequired(false);
    }
}