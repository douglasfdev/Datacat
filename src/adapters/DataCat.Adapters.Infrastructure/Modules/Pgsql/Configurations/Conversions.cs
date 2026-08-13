using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DataCat.Adapters.Infrastructure.Modules.Pgsql.Configurations;

public abstract class Conversions
{
    public class UlidToStringConverter() : ValueConverter<Ulid, string>(
        v => v.ToString(),
        v => ParseUlid(v)
    );

    private static Ulid ParseUlid(string value)
    {
        return Ulid.TryParse(value, out var ulid) ? ulid : Ulid.Empty;
    }
}