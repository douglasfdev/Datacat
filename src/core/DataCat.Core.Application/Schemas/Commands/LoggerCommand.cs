using DataCat.Core.Application.Abstractions.Contracts;

namespace DataCat.Core.Application.Schemas.Commands;

public abstract class LoggerCommand
{
    public record FindLoggerByCorrelationId(string CorrelationId) : Message, ICommand;
}