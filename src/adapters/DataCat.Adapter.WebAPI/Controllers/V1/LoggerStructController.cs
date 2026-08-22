using Asp.Versioning;
using DataCat.Core.Domain.Handlers;
using DataCat.Core.Domain.Modules.Entities;
using DataCat.Core.Domain.Services.Commands;
using DataCat.Core.Domain.Services.Queries;
using Microsoft.AspNetCore.Mvc;

namespace DataCat.Adapter.WebAPI.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
[ApiVersion("1.0")]
public class LoggerStructController(): ControllerBase
{
    [HttpGet("{correlationId}")]
    public async Task<IActionResult> FindByCorrelationId(
        IQueryHandler<LoggerQuery.FindLoggerByCorrelationId, LogStruct> createLoggerHandler,
        string correlationId,
        CancellationToken cancellationToken)
    {
        var result = await createLoggerHandler.HandleAsync(new LoggerQuery.FindLoggerByCorrelationId(correlationId), cancellationToken);
        
        if (result.Data is null)
        {
            return NotFound();
        }
        
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateLogger(
        ICommandHandler<LoggerCommand.CreateLogger, string> createLoggerHandler,
        [FromBody] LoggerCommand.CreateLogger command,
        CancellationToken cancellationToken)
    {
        var result = await createLoggerHandler.HandleAsync(command, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}