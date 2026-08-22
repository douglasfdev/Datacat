using DataCat.Core.Domain.Abstractions.Contracts;
using DataCat.Core.Domain.Handlers;
using DataCat.Core.Domain.Responses;

namespace DataCat.Core.Domain.Abstractions.Handlers;

public abstract class QueryHandler<TQuery, TResult> : IQueryHandler<TQuery, TResult> where TQuery : IQuery
{
    public abstract Task<ApiResult<TResult>> HandleAsync(TQuery query, CancellationToken cancellationToken);
}