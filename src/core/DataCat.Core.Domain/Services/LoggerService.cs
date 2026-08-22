using System.Text.Json;
using DataCat.Core.Domain.Contracts.Repositories;
using DataCat.Core.Domain.Contracts.Services;
using DataCat.Core.Domain.Modules.Entities;
using DataCat.Core.Domain.Modules.Events.Envelopes;
using DataCat.Core.Domain.Services.Commands;

namespace DataCat.Core.Domain.Services;

public class LoggerService(IDatabaseGenericRepository<LogStruct> _repository, INoSqlRepository<OutboxEnvelope> _noSqlRepository) : ILoggerService
{
    public async Task<LogStruct?> GetLoggerByCorrelationId(Ulid correlationId, CancellationToken cancellationToken)
    {
        var logger = await _repository.GetByPredicateAsync(x => x.CorrelationId == correlationId, cancellationToken);
        var query = _repository.GetQueryable();
        var result = query.Select(x => x.Log).FirstOrDefault(x => x.CorrelationId == correlationId);

        if (logger == null && result == null) return null;
        
        logger?.Log = result;
        
        return logger;
    }
    
    public async Task<LogStruct> CreateLogger(LogStruct logStruct, CancellationToken cancellationToken)
    {
        var outbox = new OutboxEnvelope(true, 2, JsonSerializer.SerializeToUtf8Bytes(logStruct), typeof(LoggerCommand.CreateLogger).AssemblyQualifiedName, DateTime.UtcNow, status: "pending");
        await _noSqlRepository.AddAsync(outbox, cancellationToken);
        return logStruct;
    }
}