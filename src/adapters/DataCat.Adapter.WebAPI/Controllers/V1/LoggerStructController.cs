using Asp.Versioning;
using DataCat.Core.Application.Ports.Handlers;
using DataCat.Core.Application.Schemas.Commands;
using DataCat.Core.Domain.Contracts.Repositories;
using DataCat.Core.Domain.Modules.Entities;
using Microsoft.AspNetCore.Mvc;

namespace DataCat.Adapter.WebAPI.Controllers.V1;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]/[action]")]
[ApiVersion("1.0")]
public class LoggerStructController(ICommandHandler<LoggerCommand.FindLoggerByCorrelationId, LogStruct> createLoggerHandler, INoSqlRepository<LogStruct> _repo): ControllerBase
{
    [HttpGet("{correlationId}")]
    public async Task<IActionResult> FindByCorrelationId(string correlationId, CancellationToken cancellationToken)
    {
        var result = await createLoggerHandler.HandleAsync(new LoggerCommand.FindLoggerByCorrelationId(correlationId), cancellationToken);
        
        if (result.Data is null)
        {
            return NotFound();
        }
        
        var structLog = new LogStruct
        {
            Environment = result?.Data?.Environment,
            CorrelationId = result.Data.CorrelationId,
            Levels = result.Data.Levels,
            Log =  result.Data.Log,
            OccurredAt =  result.Data.OccurredAt,
            Source =  result.Data.Source,
            Tenant =  result.Data.Tenant,
            CreatedAt =   result.Data.CreatedAt,
            DeletedAt =   result.Data.DeletedAt,
            Id =  result.Data.Id,
            IsDeleted =   result.Data.IsDeleted,
            UpdatedAt =   result.Data.UpdatedAt,
        };
        await _repo.AddAsync(structLog);

        if (!Ulid.TryParse(correlationId, out Ulid id)) return NotFound();
        
        var logQuery = _repo.Query(x => x.CorrelationId == id);
        
        var log = logQuery.FirstOrDefault(x => x.CorrelationId == id);
        
        return StatusCode(result.StatusCode, log);
    }
}