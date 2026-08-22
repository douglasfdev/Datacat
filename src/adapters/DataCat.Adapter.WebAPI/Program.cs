using DataCat.Adapter.GraphQL;
using DataCat.Adapter.WebAPI.Middlewares;
using DataCat.Adapters.Infrastructure;
using DataCat.Core.Common.Configurations;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.InitializeEnvironments();
builder.Services.AddDependencies(builder.Configuration);

builder.Host.UseServiceBus(builder.Environment, x => x.Discovery.DisableConventionalDiscovery());
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.MapGraphQlAdapter();
app.Run();