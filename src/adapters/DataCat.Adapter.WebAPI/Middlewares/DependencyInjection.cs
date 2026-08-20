using DataCat.Adapter.Caching;
using DataCat.Adapter.GraphQL;
using DataCat.Adapter.WebAPI.Configuration;
using DataCat.Adapters.Infrastructure;
using DataCat.Core.Application;
using DataCat.Core.Domain;

namespace DataCat.Adapter.WebAPI.Middlewares;

public static class DependencyInjection
{
    public static void AddDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        #region Principals
        
        services.AddOpenApi();
        services.AddControllers();
        services.AddCustomApiVersioning();
        services.AddDomainLayer();
        services.AddApplicationLayer();
        services.AddCacheLayer();
        services.AddDatabaseLayer(configuration);
        services.AddNoSqlLayer();
        services.AddGraphQlAdapter();

        #endregion
    }
}