using DataCat.Core.Domain.Enums;
using HotChocolate.Types;
using Ulid = DataCat.Adapter.GraphQL.Scalar.Ulid;

namespace DataCat.Adapter.GraphQL.Types;

public class LogStruct : ObjectType<Core.Domain.Modules.Entities.LogStruct>
{
    protected override void Configure(IObjectTypeDescriptor<Core.Domain.Modules.Entities.LogStruct> descriptor)
    {
        descriptor.Name("Log");

        descriptor.Field(f => f.Id).Type<NonNullType<IntType>>().Description("Identificador único do Log");
        descriptor.Field(f => f.CorrelationId).Type<NonNullType<Ulid>>().Description("Identificador Correlatado do Log");
        descriptor.Field(f => f.Source).Type<StringType>().Description("Fonte do Log");
        descriptor.Field(f => f.Tenant).Type<BooleanType>().Description("Inquilino do log");
        descriptor.Field(f => f.Environment).Type<DateTimeType>().Description("Ambiente em qual foi executado");
        descriptor.Field(f => f.Log).Type<LogType>().Description("Log literal");
        descriptor.Field(f => f.Levels).Type<EnumType<ELevel>>().Description("Quando foi executado o log");
        descriptor.Field(f => f.CreatedAt).Type<DateTimeType>().Description("Quando foi executado o log");
    }
}