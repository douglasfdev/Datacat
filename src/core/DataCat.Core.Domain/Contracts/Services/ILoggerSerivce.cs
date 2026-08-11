using DataCat.Core.Domain.Modules.Entities;

namespace DataCat.Core.Domain.Contracts.Services;

public interface ILoggerSerivce
{
    Task<LogStruct?> GetLoggerByCorrelationId(Ulid correlationId, CancellationToken cancellationToken);
}