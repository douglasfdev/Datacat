using DataCat.Adapter.Caching.Services;
using DataCat.Core.Domain.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace DataCat.Adapter.Caching;

public static class CacheDependencyInjectionLayer
{
    public static void AddCacheLayer(this IServiceCollection services)
    {
        services.AddScoped<ICacheProvider, CacheProvider>();
    }
}