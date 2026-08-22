using DataCat.Core.Domain.Responses;

namespace DataCat.Core.Domain.Handlers;

public interface ICommandHandler<in TCommand, TResult>
{
    Task<ApiResult<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}