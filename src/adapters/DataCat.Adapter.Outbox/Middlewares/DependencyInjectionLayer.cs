using DataCat.Adapters.Infrastructure;
using DataCat.Core.Domain;
using DataCat.Core.Domain.Contracts.Envelopes;
using DataCat.Core.Domain.Modules.Events.Envelopes;
using DataCat.Core.Domain.Services.Events;

namespace DataCat.Adapter.Outbox.Middlewares;

public static class DependencyInjectionLayer
{
    public static void AddMiddlewares(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDomainLayer();
        services.AddNoSqlLayer();
        services.AddDatabaseLayer(configuration);
        
        services.AddScoped<IConsumerStrategy<OutboxEnvelope>, RegisterLogger<OutboxEnvelope>>();
    }
}