using Asp.Versioning;
using DataCat.Core.Application.Ports.Handlers;
using DataCat.Core.Application.Schemas.Commands;
using DataCat.Core.Domain.Enums;
using DataCat.Core.Domain.Modules.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DataCat.Adapter.WebAPI.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
[ApiVersion("1.0")]
public class LoggerStructController(ICommandHandler<LoggerCommand.FindLoggerByCorrelationId, LogStruct> createLoggerHandler): ControllerBase
{
    [HttpGet("{correlationId}")]
    public async Task<IActionResult> FindByCorrelationId(string correlationId, CancellationToken cancellationToken)
    {
        var result = await createLoggerHandler.HandleAsync(new LoggerCommand.FindLoggerByCorrelationId(correlationId), cancellationToken);

        return StatusCode(result.StatusCode, result);
    }
}