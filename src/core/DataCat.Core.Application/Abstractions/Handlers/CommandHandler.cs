using DataCat.Core.Application.Abstractions.Contracts;
using DataCat.Core.Application.Ports.Handlers;
using DataCat.Core.Application.Responses;

namespace DataCat.Core.Application.Abstractions.Handlers;

public abstract class CommandHandler<TCommand, TResult> : ICommandHandler<TCommand, TResult> where TCommand : ICommand
{
    public abstract Task<ApiResult<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}