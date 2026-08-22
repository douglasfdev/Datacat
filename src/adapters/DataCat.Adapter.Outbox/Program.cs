using DataCat.Adapter.Outbox;
using DataCat.Adapter.Outbox.Configuration;
using DataCat.Adapter.Outbox.Middlewares;
using DataCat.Adapters.Infrastructure;
using DataCat.Core.Common.Broker;
using DataCat.Core.Common.Configurations;
using Wolverine.Attributes;

[assembly: WolverineModule]
var host = Host.CreateDefaultBuilder(args);
host.ConfigureServices((ctx, services) =>
{
    ctx.Configuration.InitializeEnvironments();
    services.AddMiddlewares(ctx.Configuration);
    var hostEnvironmentAdapter = new HostEnvironmentAdapter(ctx.HostingEnvironment);
    host.UseServiceBus(hostEnvironmentAdapter, opts => opts.ListenToExchangeQueues("logger.created"));
});

var app = host.Build();
await app.RunAsync();