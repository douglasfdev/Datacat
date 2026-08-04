using DataCat.Core.Application.Abstractions.Contracts;
using DataCat.Core.Domain.Enums;
using DataCat.Core.Domain.Modules.Entities;

namespace DataCat.Core.Application.Schemas.Commands;

public abstract class LoggerCommand
{
    public record CreateLogStruct(string Type, string Environment, Log Logger, ELevel Level) : Message, ICommand;
}