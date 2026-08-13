using DataCat.Core.Common.Configurations;
using DataCat.Core.Common.Options;
using MongoDB.Driver;

namespace DataCat.Adapters.Infrastructure.Modules.NoSql.Context;

public class MongoContext(IMongoClient _client): IMongoContext
{
    private IClientSessionHandle? _session;

    public IMongoDatabase Connect()
        => _client.GetDatabase(EnvironmentVariable
            .TryGetEnvironment<MongoDbOptions>(nameof(MongoDbOptions)).Database);

    public IClientSessionHandle Session
        => _session ??= _client.StartSession();

    public bool HasSession => _session != null;

    public async Task<IClientSessionHandle> StartSessionAsync()
        => _session ??= await _client.StartSessionAsync();

    public void Dispose()
    {
        _session?.Dispose();
    }
}