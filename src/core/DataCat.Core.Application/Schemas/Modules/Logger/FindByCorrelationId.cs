using DataCat.Core.Application.Abstractions.Handlers;
using DataCat.Core.Application.Responses;
using DataCat.Core.Application.Schemas.Commands;
using DataCat.Core.Domain.Contracts;
using DataCat.Core.Domain.Contracts.Services;
using DataCat.Core.Domain.Modules.Entities;
using Microsoft.Extensions.Logging;

namespace DataCat.Core.Application.Schemas.Modules.Logger;

public class FindByCorrelationId(
    ILogger<FindByCorrelationId> _logger,
    ILoggerSerivce _service
    ): CommandHandler<LoggerCommand.FindLoggerByCorrelationId, LogStruct>
{
    public override async Task<ApiResult<LogStruct>> HandleAsync(LoggerCommand.FindLoggerByCorrelationId command, CancellationToken cancellationToken)
    {
        if (!Ulid.TryParse(command.CorrelationId, out Ulid ulidParsed)) _logger.LogInformation("Invalid GUID");
        var result = await _service.GetLoggerByCorrelationId(ulidParsed);

        var hasResult = result != null;
        
        return ApiResult<LogStruct>.Success(hasResult ? "tudo ok" : "deu problema", result,  hasResult ? 200 : 400);
    }
}