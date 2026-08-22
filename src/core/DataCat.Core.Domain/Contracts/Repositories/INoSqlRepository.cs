using System.Linq.Expressions;

namespace DataCat.Core.Domain.Contracts.Repositories;

public interface INoSqlRepository<TEntity> : IDisposable where TEntity : class
{
    IQueryable<TEntity> Query(Expression<Func<TEntity, bool>>? filter);
    Task<List<TEntity>> GetAllAsync();
    Task<TEntity?> GetByIdAsync(string id);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken);

    Task AddMany(List<TEntity> entity, CancellationToken token);
    Task UpdateAsync(string id, TEntity entity);
    Task DeleteAsync(string id);
    Task DeleteManyAsync(List<string> ids);
}