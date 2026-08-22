using DataCat.Core.Domain.Abstractions.Contracts;
using DataCat.Core.Domain.Responses;

namespace DataCat.Core.Domain.Handlers;

public interface IQueryHandler<TQuery, TResponse> where TQuery : IQuery
{
    Task<ApiResult<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken);
}