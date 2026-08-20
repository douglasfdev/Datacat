using DataCat.Core.Application.Ports.Handlers;
using DataCat.Core.Application.Responses;
using DataCat.Core.Application.Schemas.Commands;
using HotChocolate;
using HotChocolate.Types;

namespace DataCat.Adapter.GraphQL.Queries;

[ExtendObjectType("LogStruct")]
public class LogStruct
{
    public async Task<ApiResult<Core.Domain.Modules.Entities.LogStruct>> FindByCorrelationId(
        [Service] ICommandHandler<LoggerCommand.FindLoggerByCorrelationId, Core.Domain.Modules.Entities.LogStruct> handler,
        LoggerCommand.FindLoggerByCorrelationId input,
        CancellationToken cancellationToken
    )
    {
        return await handler.HandleAsync(input, cancellationToken);
    }
}