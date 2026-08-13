using MongoDB.Driver;

namespace DataCat.Adapters.Infrastructure.Modules.NoSql.Context;

public interface INoSqlContext : IDisposable
{
    IMongoDatabase Connect();
    IClientSessionHandle? Session { get; }
    bool HasSession { get; }
    Task<IClientSessionHandle> StartSessionAsync();
}