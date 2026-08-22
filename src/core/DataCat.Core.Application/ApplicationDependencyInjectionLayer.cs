using DataCat.Core.Application.Ports.EventSourcing;
using DataCat.Core.Application.Ports.Handlers;
using DataCat.Core.Application.Schemas.Modules.Logger;
using DataCat.Core.Application.Schemas.Queries;
using DataCat.Core.Domain.Modules.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace DataCat.Core.Application;

public static class ApplicationDependencyInjectionLayer
{
    public static void AddApplicationLayer(this IServiceCollection services)
    {
        #region Outbox Pattern Configuration
        
        services.AddSingleton<IOutboxEventDispatcher, OutboxEventDispatcher>();
        
        services.AddTransient<OutboxConsumer>();
        
        services.AddTransient<IOutboxHandler, LoggerOutboxHandler>();
        
        #endregion

        #region Command Handlers
        
        services.AddTransient<ICommandHandler<LoggerQuery.FindLoggerByCorrelationId, LogStruct>, FindByCorrelationId>();

        #endregion

        #region Query Handlers

        // services.AddTransient<IQueryHandler<ProductQueries.GetProductById, Product>, GetProductByIdHandler>();

        #endregion
    }
}