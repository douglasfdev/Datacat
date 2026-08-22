using DataCat.Adapters.Infrastructure.Modules.Broker.Policies;
using DataCat.Adapters.Infrastructure.Modules.NoSql.Context;
using DataCat.Adapters.Infrastructure.Modules.Pgsql.Contexts;
using DataCat.Adapters.Infrastructure.Repositories;
using DataCat.Core.Common.Broker;
using DataCat.Core.Common.Configurations;
using DataCat.Core.Common.Options;
using DataCat.Core.Domain.Contracts.Repositories;
using JasperFx.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Driver;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.RabbitMQ;

namespace DataCat.Adapters.Infrastructure;

public static class InfrastructureDependencyInjectionLayer
{
    public static void AddDatabaseLayer(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DatabaseConnection");
        services.AddDbContext<DatabaseReadContext>(options => options.UseNpgsql(connectionString).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));
        services.AddDbContext<DatabaseWriteContext>(options => options.UseNpgsql(connectionString));
        
        services.AddScoped(typeof(DatabaseGenericRepository<>));
        
        services.AddScoped(typeof(IDatabaseGenericRepository<>), typeof(DatabaseGenericRepository<>));
        services.AddScoped(typeof(IDatabaseWriteRepository<>), typeof(DatabaseWrite<>));
        services.AddScoped(typeof(IDatabaseReadRepository<>), typeof(DatabaseRead<>));
    }

    public static void AddNoSqlLayer(this IServiceCollection services)
    {
        var mongoConnectionString = EnvironmentVariable.TryGetEnvironment<MongoDbOptions>(nameof(MongoDbOptions)).ConnectionString;
        
        services.AddMongoDb(mongoConnectionString);
    }
    
    private static void AddMongoDb(this IServiceCollection services, string connectionStringKey)
    {
        services.AddSingleton<IMongoClient>(sp =>
        {
            var settings = MongoClientSettings.FromConnectionString(connectionStringKey);
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
            settings.ConnectTimeout = TimeSpan.FromSeconds(5);
            settings.SocketTimeout = TimeSpan.FromSeconds(5);

            return new MongoClient(settings);
        });

        services.AddScoped<INoSqlContext, MongoContext>();
        services.AddScoped(typeof(INoSqlRepository<>), typeof(NoSqlRepository<>));
    }


    public static void UseServiceBus(this IHostBuilder host, IHostEnvironment env, Action<WolverineOptions>? configure = null)
    {
        host.UseWolverine(opts =>
        {
            configure?.Invoke(opts);
            var connection = new Uri(EnvironmentVariable.TryGetEnvironment<Broker>(nameof(Broker))
                .ConnectionString!);

            opts.UseRabbitMq(connection)
                .AutoProvision()
                .DeclareExchanges()
                .EnableWolverineControlQueues();
            
            opts.Policies.DisableConventionalLocalRouting();
            opts.Policies.UseDurableOutboxOnAllSendingEndpoints();
            opts.Policies.UseDurableInboxOnAllListeners();

            opts.RegisterTopicRouters();

            opts.Policies.OnException<HttpRequestException>()
                .Or<MongoException>()
                .RetryWithCooldown(500.Milliseconds(), 1.Seconds(), 5.Seconds());

            // opts.Policies.OnException<BusinessException>()
            //     .MoveToErrorQueue();
            
            opts.Policies.Add<IdempotencyPolicy>();

            opts.Policies.OnException<Exception>()
                .MoveToErrorQueue();

            // opts.Policies.AllLocalQueues(queue =>
            // {
            //     queue.MaximumParallelMessages(10);
            // });

            if (env.IsDevelopment())
            {
                opts.Durability.Mode = DurabilityMode.Solo;
            }
        });
    }
}