using DataCat.Core.Application.Ports.Handlers;
using DataCat.Core.Application.Schemas.Commands;
using DataCat.Core.Application.Schemas.Modules.Logger;
using DataCat.Core.Domain.Modules.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace DataCat.Core.Application;

public static class ApplicationDependencyInjectionLayer
{
    public static void AddApplicationLayer(this IServiceCollection services)
    {
        #region Command Handlers
        
        services.AddTransient<ICommandHandler<LoggerCommand.FindLoggerByCorrelationId, LogStruct>, FindByCorrelationId>();

        #endregion

        #region Query Handlers

        // services.AddTransient<IQueryHandler<ProductQueries.GetProductById, Product>, GetProductByIdHandler>();

        #endregion
    }
}