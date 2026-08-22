using DataCat.Core.Application.Abstractions.Contracts;

namespace DataCat.Core.Application.Schemas.Queries;

public abstract class LoggerQuery
{
    public record FindLoggerByCorrelationId(string CorrelationId) : Message, ICommand;
}