using DataCat.Adapters.Infrastructure.Modules.Pgsql.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DataCat.Adapters.Infrastructure.Modules.Pgsql.Contexts;

public class DatabaseReadContext(DbContextOptions<DatabaseReadContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        // modelBuilder.Entity<>().HasNoKey().ToView(nameof());
        // modelBuilder.Entity<>().HasNoKey().ToView(nameof());
        // modelBuilder.Entity<>().HasNoKey().ToView(nameof());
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