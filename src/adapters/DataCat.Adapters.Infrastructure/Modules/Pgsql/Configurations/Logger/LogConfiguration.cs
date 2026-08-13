using DataCat.Core.Domain.Modules.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataCat.Adapters.Infrastructure.Modules.Pgsql.Configurations.Logger;

public class LogConfiguration: AggregateRootConfiguration<Log>
{
    public override void Configure(EntityTypeBuilder<Log> builder)
    {
        base.Configure(builder);

        builder.ToTable("log");
    }
}