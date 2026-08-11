using DataCat.Core.Domain.Contracts.Repositories;
using DataCat.Core.Domain.Contracts.Services;
using DataCat.Core.Domain.Modules.Entities;

namespace DataCat.Core.Domain.Services;

public class LoggerService(IDatabaseGenericRepository<LogStruct> _repository) : ILoggerSerivce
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
}