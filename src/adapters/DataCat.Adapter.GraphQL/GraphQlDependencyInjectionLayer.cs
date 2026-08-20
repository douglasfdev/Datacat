using DataCat.Adapter.GraphQL.ErrorHandling;
using DataCat.Adapter.GraphQL.Queries;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Ulid = DataCat.Adapter.GraphQL.Scalar.Ulid;

namespace DataCat.Adapter.GraphQL;

public static class GraphQlDependencyInjectionLayer
{
    public static void AddGraphQlAdapter(this IServiceCollection services)
    {
        services
            .AddGraphQLServer()
            // .AddAuthorization()
            .AddQueryType(d => d.Name("LogStruct"))
            .AddTypeExtension<LogStruct>()
            .AddType<Types.LogStruct>()
            .AddType<Ulid>()
            .AddErrorFilter<GraphQlErrorFilter>()
            .ModifyOptions(o =>
            {
                o.SortFieldsByName = true;
            });
    }

    public static void MapGraphQlAdapter(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGraphQL("/graphql");
        endpoints.MapGraphQLSchema("/graphql/schema");
    }
}