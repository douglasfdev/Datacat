using DataCat.Core.Domain.Modules.Entities;

namespace DataCat.Core.Domain.Contracts.Services;

public interface ILoggerService
{
    Task<LogStruct?> GetLoggerByCorrelationId(Ulid correlationId, CancellationToken cancellationToken);
    Task<LogStruct> CreateLogger(LogStruct logStruct, CancellationToken cancellationToken);
}