using DataCat.Core.Application.Abstractions.Handlers;
using DataCat.Core.Application.Responses;
using DataCat.Core.Application.Schemas.Commands;
using DataCat.Core.Domain.Modules.Entities;

namespace DataCat.Core.Application.Schemas.Modules.Logger;

public class CreateLoggerHandler : CommandHandler<LoggerCommand.CreateLogStruct, LogStruct>
{
    public override async Task<ApiResult<LogStruct>> HandleAsync(LoggerCommand.CreateLogStruct command, CancellationToken cancellationToken)
    {
        var result = new LogStruct
        {
            Type =  command.Type,
            Environment =  command.Environment,
            Log = command.Logger,
            Levels = command.Level,
        };
        
        return await Task.FromResult(ApiResult<LogStruct>.Success("tudo ok", result));
    }
}