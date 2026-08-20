using DataCat.Core.Domain.Modules.Entities;
using HotChocolate.Types;

namespace DataCat.Adapter.GraphQL.Types;

public class LogType : ObjectType<Log>
{
    protected override void Configure(IObjectTypeDescriptor<Log> descriptor)
    {
        descriptor.Name("LogEntry");

        descriptor.Field(f => f.Text).Type<StringType>();
        descriptor.Field(f => f.Object).Type<StringType>();
    }
}