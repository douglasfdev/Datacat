using DataCat.Core.Application.Abstractions.Contracts;
using DataCat.Core.Application.Responses;

namespace DataCat.Core.Application.Ports.Handlers;

public interface ICommandHandler<in TCommand, TResult>
{
    Task<ApiResult<TResult>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}