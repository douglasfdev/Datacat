using DataCat.Adapter.GraphQL;
using DataCat.Adapter.WebAPI.Middlewares;
using DataCat.Adapters.Infrastructure;
using DataCat.Core.Common.Configurations;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.InitializeEnvironments();
builder.Services.AddDependencies(builder.Configuration);

var app = builder.Build();
builder.Host.UseServiceBus(app.Environment, x => x.Discovery.DisableConventionalDiscovery());

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.MapGraphQlAdapter();
app.Run();