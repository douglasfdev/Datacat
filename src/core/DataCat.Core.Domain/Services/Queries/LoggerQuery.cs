using DataCat.Core.Domain.Abstractions.Contracts;

namespace DataCat.Core.Domain.Services.Queries;

public abstract class LoggerQuery
{
    public record FindLoggerByCorrelationId(string CorrelationId) : Message, IQuery;
}