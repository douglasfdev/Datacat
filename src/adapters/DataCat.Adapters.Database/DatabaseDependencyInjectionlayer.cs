using DataCat.Adapters.Database.Modules.Pgsql.Contexts;
using DataCat.Adapters.Database.Modules.Pgsql.Repositories;
using DataCat.Core.Domain.Contracts.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataCat.Adapters.Database;

public static class DatabaseDependencyInjectionlayer
{
    public static void AddDatabaseLayer(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DatabaseConnection");
        services.AddDbContext<DatabaseReadContext>(options => options.UseNpgsql(connectionString).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));
        services.AddDbContext<DatabaseWriteContext>(options => options.UseNpgsql(connectionString));
        
        services.AddScoped(typeof(DatabaseGenericRepository<>));
        
        services.AddScoped(typeof(IDatabaseGenericRepository<>), typeof(DatabaseGenericRepository<>));
        services.AddScoped(typeof(IDatabaseWriteRepository<>), typeof(DatabaseWrite<>));
        services.AddScoped(typeof(IDatabaseReadRepository<>), typeof(DatabaseRead<>));
    }
}