using DataCat.Adapter.GraphQL.ErrorHandling;
using HotChocolate.Types;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using HotChocolate.Execution.Configuration;

namespace DataCat.Adapter.GraphQL;

public static class GraphQlDependencyInjectionLayer
{
    public static void AddGraphQlAdapter(this IServiceCollection services, params Assembly[] assemblies)
    {
        var assembliesToScan = assemblies.Length > 0 
            ? assemblies 
            : new[] { Assembly.GetExecutingAssembly() };

        services
            .AddGraphQLServer()
            .AddQueryType(d => d.Name("Query"))
            // .AddMutationType(d => d.Name("Mutation"))
            .RegisterGraphQlTypesFromAssemblies(assembliesToScan)
            .AddErrorFilter<GraphQlErrorFilter>()
            .ModifyOptions(o =>
            {
                o.SortFieldsByName = true;
            });
    }

    private static IRequestExecutorBuilder RegisterGraphQlTypesFromAssemblies(this IRequestExecutorBuilder builder, Assembly[] assemblies)
    {
        var typeRegistrars = new IGraphQLTypeRegistrar[]
        {
            new TypeExtensionRegistrar(),
            new ObjectTypeRegistrar(),
            new ScalarTypeRegistrar(),
            new InputObjectTypeRegistrar(),
            new EnumTypeRegistrar(),
            new InterfaceTypeRegistrar()
        };

        foreach (var assembly in assemblies)
        {
            var types = assembly.GetTypes();

            foreach (var registrar in typeRegistrars)
            {
                registrar.RegisterTypes(builder, types);
            }
        }

        return builder;
    }

    public static void MapGraphQlAdapter(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGraphQL("/graphql");
        endpoints.MapGraphQLSchema("/graphql/schema");
    }
}

internal interface IGraphQLTypeRegistrar
{
    void RegisterTypes(IRequestExecutorBuilder builder, Type[] types);
}

internal class TypeExtensionRegistrar : IGraphQLTypeRegistrar
{
    public void RegisterTypes(IRequestExecutorBuilder builder, Type[] types)
    {
        var typeExtensions = types
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition)
            .Where(t => t.GetCustomAttributes<ExtendObjectTypeAttribute>().Any())
            .ToArray();

        foreach (var extension in typeExtensions)
        {
            builder.AddTypeExtension(extension);
        }
    }
}

internal class ObjectTypeRegistrar : IGraphQLTypeRegistrar
{
    public void RegisterTypes(IRequestExecutorBuilder builder, Type[] types)
    {
        var objectTypes = types
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition)
            .Where(t => IsBaseType(t, typeof(ObjectType<>)))
            .ToArray();

        foreach (var objectType in objectTypes)
        {
            builder.AddType(objectType);
        }
    }

    private static bool IsBaseType(Type type, Type genericBaseType)
    {
        while (type.BaseType != null)
        {
            if (type.BaseType.IsGenericType && 
                type.BaseType.GetGenericTypeDefinition() == genericBaseType)
            {
                return true;
            }
            type = type.BaseType;
        }
        return false;
    }
}

internal class ScalarTypeRegistrar : IGraphQLTypeRegistrar
{
    public void RegisterTypes(IRequestExecutorBuilder builder, Type[] types)
    {
        var scalarTypes = types
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition)
            .Where(t => IsScalarType(t))
            .ToArray();

        foreach (var scalarType in scalarTypes)
        {
            builder.AddType(scalarType);
        }
    }

    private static bool IsScalarType(Type type)
    {
        var baseType = type.BaseType;
        while (baseType != null)
        {
            if (baseType.IsGenericType && 
                baseType.GetGenericTypeDefinition() == typeof(ScalarType<,>))
            {
                return true;
            }
            if (baseType.Name == "ScalarType")
            {
                return true;
            }
            baseType = baseType.BaseType;
        }
        return false;
    }
}

internal class InputObjectTypeRegistrar : IGraphQLTypeRegistrar
{
    public void RegisterTypes(IRequestExecutorBuilder builder, Type[] types)
    {
        var inputTypes = types
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition)
            .Where(t => IsBaseType(t, typeof(InputObjectType<>)))
            .ToArray();

        foreach (var inputType in inputTypes)
        {
            builder.AddType(inputType);
        }
    }

    private static bool IsBaseType(Type type, Type genericBaseType)
    {
        while (type.BaseType != null)
        {
            if (type.BaseType.IsGenericType && 
                type.BaseType.GetGenericTypeDefinition() == genericBaseType)
            {
                return true;
            }
            type = type.BaseType;
        }
        return false;
    }
}

internal class EnumTypeRegistrar : IGraphQLTypeRegistrar
{
    public void RegisterTypes(IRequestExecutorBuilder builder, Type[] types)
    {
        var enumTypes = types
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition)
            .Where(t => IsBaseType(t, typeof(EnumType<>)))
            .ToArray();

        foreach (var enumType in enumTypes)
        {
            builder.AddType(enumType);
        }
    }

    private static bool IsBaseType(Type type, Type genericBaseType)
    {
        while (type.BaseType != null)
        {
            if (type.BaseType.IsGenericType && 
                type.BaseType.GetGenericTypeDefinition() == genericBaseType)
            {
                return true;
            }
            type = type.BaseType;
        }
        return false;
    }
}

internal class InterfaceTypeRegistrar : IGraphQLTypeRegistrar
{
    public void RegisterTypes(IRequestExecutorBuilder builder, Type[] types)
    {
        var interfaceTypes = types
            .Where(t => t.IsClass && !t.IsAbstract && !t.IsGenericTypeDefinition)
            .Where(t => IsBaseType(t, typeof(InterfaceType<>)))
            .ToArray();

        foreach (var interfaceType in interfaceTypes)
        {
            builder.AddType(interfaceType);
        }
    }

    private static bool IsBaseType(Type type, Type genericBaseType)
    {
        while (type.BaseType != null)
        {
            if (type.BaseType.IsGenericType && 
                type.BaseType.GetGenericTypeDefinition() == genericBaseType)
            {
                return true;
            }
            type = type.BaseType;
        }
        return false;
    }
}