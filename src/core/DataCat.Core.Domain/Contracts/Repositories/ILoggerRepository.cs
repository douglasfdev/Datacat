using DataCat.Core.Domain.Modules.Entities;

namespace DataCat.Core.Domain.Contracts.Repositories;

public interface ILoggerRepository
{
    Task<LogStruct> GetRepositoryById(Ulid id);
}