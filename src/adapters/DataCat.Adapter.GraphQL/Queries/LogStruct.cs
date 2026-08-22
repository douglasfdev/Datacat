using DataCat.Core.Application.Ports.Handlers;
using DataCat.Core.Application.Responses;
using DataCat.Core.Application.Schemas.Queries;
using HotChocolate;
using HotChocolate.Types;

namespace DataCat.Adapter.GraphQL.Queries;

[ExtendObjectType("Query")]
public class LogStruct
{
    public async Task<ApiResult<Core.Domain.Modules.Entities.LogStruct>> FindByCorrelationId(
        [Service] ICommandHandler<LoggerQuery.FindLoggerByCorrelationId, Core.Domain.Modules.Entities.LogStruct> handler,
        LoggerQuery.FindLoggerByCorrelationId input,
        CancellationToken cancellationToken
    )
    {
        return await handler.HandleAsync(input, cancellationToken);
    }
}