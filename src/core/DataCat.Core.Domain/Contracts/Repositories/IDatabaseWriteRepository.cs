using DataCat.Core.Domain.Aggregates;

namespace DataCat.Core.Domain.Contracts.Repositories;

public interface IDatabaseWriteRepository<T> where T : AggregateRoot
{
    Task<int> CommitAsync();
    Task AddAsync(T entity, CancellationToken cancellationToken);
    Task AddRangeAsync(IEnumerable<T> entities);
    void Update(T entity);
    void UpdateRange(IEnumerable<T> entities);
    Task<bool> DeleteAsync(T entity);
}