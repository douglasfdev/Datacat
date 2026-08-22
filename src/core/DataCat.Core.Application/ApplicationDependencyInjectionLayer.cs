using DataCat.Core.Application.Ports.EventSourcing;
using DataCat.Core.Application.Schemas.Modules.Logger;
using DataCat.Core.Domain.Contracts.Envelopes;
using DataCat.Core.Domain.Handlers;
using DataCat.Core.Domain.Modules.Entities;
using DataCat.Core.Domain.Services.Commands;
using DataCat.Core.Domain.Services.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace DataCat.Core.Application;

public static class ApplicationDependencyInjectionLayer
{
    public static void AddApplicationLayer(this IServiceCollection services)
    {
        #region Outbox Pattern Configuration
        
        services.AddScoped<IOutboxEventDispatcher, OutboxEventDispatcher>();
        
        services.AddTransient<OutboxConsumer>();
        
        services.AddTransient<IOutboxHandler, LoggerOutboxHandler>();
        
        #endregion

        #region Command Handlers
        
        services.AddTransient<ICommandHandler<LoggerCommand.CreateLogger, string>, CreateLoggerStruct>();

        #endregion

        #region Query Handlers

        services.AddTransient<IQueryHandler<LoggerQuery.FindLoggerByCorrelationId, LogStruct>, FindByCorrelationId>();

        #endregion
    }
}