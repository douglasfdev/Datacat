using DataCat.Adapters.Database.Modules.Pgsql.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DataCat.Adapters.Database.Modules.Pgsql.Contexts;

public class DatabaseWriteContext(DbContextOptions<DatabaseWriteContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }
    
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<Ulid>()
            .HaveConversion<Conversions.UlidToStringConverter>();
        
        configurationBuilder.Properties<string>()
            .AreUnicode(false)
            .HaveMaxLength(1024);
    }
}