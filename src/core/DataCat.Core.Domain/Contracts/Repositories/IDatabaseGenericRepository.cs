using DataCat.Core.Domain.Aggregates;

namespace DataCat.Core.Domain.Contracts.Repositories;

public interface IDatabaseGenericRepository<T> : IDatabaseReadRepository<T>, IDatabaseWriteRepository<T> 
    where T : AggregateRoot { }