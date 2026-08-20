using DataCat.Core.Application.Responses;
using HotChocolate.Types;

namespace DataCat.Adapter.GraphQL.Types;

public class ApiResult<TDataType, T> : ObjectType<ApiResult<T>> where TDataType : ObjectType<T>
{
    protected override void Configure(IObjectTypeDescriptor<ApiResult<T>> descriptor)
    {
        descriptor.Name($"ApiResult_{typeof(T).Name}");

        descriptor.Field(f => f.IsSuccess).Type<NonNullType<BooleanType>>().Description("Indica se a operação foi bem-sucedida");
        descriptor.Field(f => f.Data).Type<TDataType>().Description("Dados retornados");
        descriptor.Field(f => f.Message).Type<StringType>().Description("Mensagem da operação");
        descriptor.Field(f => f.Errors).Type<ListType<StringType>>().Description("Lista de erros");
        descriptor.Field(f => f.StatusCode).Type<IntType>().Description("Código HTTP de status");
    }
}

public class LogScructApiResultType : ApiResult<LogStruct, Core.Domain.Modules.Entities.LogStruct>;