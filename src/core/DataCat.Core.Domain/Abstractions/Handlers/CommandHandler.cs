using DataCat.Core.Domain.Abstractions.Contracts;
using DataCat.Core.Domain.Handlers;
using DataCat.Core.Domain.Responses;

namespace DataCat.Core.Domain.Abstractions.Handlers;

public abstract class CommandHandler<TCommand, TResult> : ICommandHandler<TCommand, TResult> where TCommand : ICommand
{
    public abstract Task<ApiResult<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}