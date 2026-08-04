using DataCat.Adapter.Caching;
using DataCat.Adapter.WebAPI.Configuration;
using DataCat.Core.Application;

namespace DataCat.Adapter.WebAPI.Middlewares;

public static class DependencyInjection
{
    public static void AddDependencies(this IServiceCollection services)
    {
        #region Principals
        
        services.AddOpenApi();
        services.AddControllers();
        services.AddCustomApiVersioning();
        services.AddApplicationLayer();
        services.AddCacheLayer();
        
        #endregion
    }
}