using DataCat.Core.Application.Abstractions.Handlers;
using DataCat.Core.Application.Responses;
using DataCat.Core.Application.Schemas.Commands;
using DataCat.Core.Application.Schemas.Queries;
using DataCat.Core.Domain.Contracts.Services;
using DataCat.Core.Domain.Modules.Entities;
using Microsoft.Extensions.Logging;

namespace DataCat.Core.Application.Schemas.Modules.Logger;

public class FindByCorrelationId(
    ILogger<FindByCorrelationId> _logger,
    ILoggerSerivce _service
    ): CommandHandler<LoggerQuery.FindLoggerByCorrelationId, LogStruct>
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