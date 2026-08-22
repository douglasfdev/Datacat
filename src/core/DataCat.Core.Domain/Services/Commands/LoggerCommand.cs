using DataCat.Core.Domain.Abstractions.Contracts;
using DataCat.Core.Domain.Enums;
using DataCat.Core.Domain.Modules.Entities;

namespace DataCat.Core.Domain.Services.Commands;

public abstract class LoggerCommand
{
    public record CreateLogger(string Source, Log Log, string Environment, ELevel Level) : Message, ICommand;
}