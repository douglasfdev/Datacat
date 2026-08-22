using DataCat.Core.Domain.Abstractions.Handlers;
using DataCat.Core.Domain.Contracts.Services;
using DataCat.Core.Domain.Modules.Entities;
using DataCat.Core.Domain.Responses;
using DataCat.Core.Domain.Services.Commands;
using Microsoft.Extensions.Logging;

namespace DataCat.Core.Application.Schemas.Modules.Logger;

public class CreateLoggerStruct(
    ILogger<CreateLoggerStruct> _logger,
    ILoggerService _service
) : CommandHandler<LoggerCommand.CreateLogger, string>
{
    public override async Task<ApiResult<string>> HandleAsync(LoggerCommand.CreateLogger command, CancellationToken cancellationToken)
    {
        var createLogger = LogStruct.Create(command.Source, command.Log, command.Environment, command.Level);
        try
        {
            await _service.CreateLogger(createLogger, cancellationToken);
            return ApiResult<string>.Success("Log created successfully", 202);
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
            return ApiResult<string>.Failure(e.Message);
        }
    }
}