using DataCat.Core.Domain.Contracts.Services;
using DataCat.Core.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DataCat.Core.Domain;

public static class DomainDependencyInjectionLayer
{
    public static void AddDomainLayer(this IServiceCollection services)
    {
        services.AddTransient<ILoggerSerivce, LoggerService>();
    }
}