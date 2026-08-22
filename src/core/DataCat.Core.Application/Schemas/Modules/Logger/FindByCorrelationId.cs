using DataCat.Core.Domain.Abstractions.Handlers;
using DataCat.Core.Domain.Contracts.Services;
using DataCat.Core.Domain.Modules.Entities;
using DataCat.Core.Domain.Responses;
using DataCat.Core.Domain.Services.Queries;
using Microsoft.Extensions.Logging;

namespace DataCat.Core.Application.Schemas.Modules.Logger;

public class FindByCorrelationId(
    ILogger<FindByCorrelationId> _logger,
    ILoggerService _service
    ): QueryHandler<LoggerQuery.FindLoggerByCorrelationId, LogStruct>
{
    public override async Task<ApiResult<LogStruct>> HandleAsync(LoggerQuery.FindLoggerByCorrelationId command, CancellationToken cancellationToken)
    {
        if (!Ulid.TryParse(command.CorrelationId, out Ulid ulidParsed)) _logger.LogInformation("Invalid GUID");
        var result = await _service.GetLoggerByCorrelationId(ulidParsed, cancellationToken);

        var hasResult = result != null;

        return hasResult
            ? ApiResult<LogStruct>.Success(result, 200)
            : ApiResult<LogStruct>.Failure(["deu problema"], 400);
    }
}