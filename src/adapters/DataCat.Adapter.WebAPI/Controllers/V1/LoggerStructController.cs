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
public class LoggerStructController(ICommandHandler<LoggerCommand.CreateLogStruct, LogStruct> createLoggerHandler): ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LoggerCommand.CreateLogStruct request, CancellationToken cancellationToken)
    {
        var result = await createLoggerHandler.HandleAsync(request, cancellationToken);

        return StatusCode(result.StatusCode, result.Data);
    }
}

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}