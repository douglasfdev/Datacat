using DataCat.Core.Domain.Modules.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataCat.Adapters.Infrastructure.Modules.Pgsql.Configurations.Logger;

public class LoggerConfiguration : AggregateRootConfiguration<LogStruct>
{
    public override void Configure(EntityTypeBuilder<LogStruct> builder)
    {
        base.Configure(builder);

        builder.ToTable("log_structs");
        
        builder
            .HasOne(x => x.Log)
            .WithOne()
            .HasForeignKey<LogStruct>("log_id")
            .IsRequired();
    }
}