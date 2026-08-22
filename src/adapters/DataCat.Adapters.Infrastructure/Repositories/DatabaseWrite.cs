using DataCat.Adapters.Infrastructure.Modules.Pgsql.Contexts;
using DataCat.Core.Domain.Aggregates;
using DataCat.Core.Domain.Contracts.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DataCat.Adapters.Infrastructure.Repositories;

public class DatabaseWrite<T>(DatabaseWriteContext _context) : IDatabaseWriteRepository<T> where T : AggregateRoot
{
    private readonly DbSet<T> _dbSet = _context.Set<T>();

    public async Task<int> CommitAsync()
    {
        try
        {
            return await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            throw new Exception("Erro ao persistir dados no PostgreSQL.", ex);
        }
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _dbSet.AddRangeAsync();
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void UpdateRange(IEnumerable<T> entities)
    {
        _dbSet.UpdateRange(entities);
    }

    public async Task<bool> DeleteAsync(T entity)
    {
        entity.IsDeleted = true;
        _dbSet.Update(entity);
        var saved = await _context.SaveChangesAsync();
        return saved > 0;
    }
}