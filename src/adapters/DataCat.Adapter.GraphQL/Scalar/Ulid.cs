using System.Diagnostics.CodeAnalysis;
using HotChocolate.Language;
using HotChocolate.Types;

namespace DataCat.Adapter.GraphQL.Scalar;

public class Ulid : ScalarType<System.Ulid, StringValueNode>
{
    public Ulid() : base("Ulid", BindingBehavior.Implicit)
    {
    }

    public override IValueNode ParseResult(object? resultValue)
    {
        return resultValue is System.Ulid ulid
            ? new StringValueNode(ulid.ToString())
            : throw new SerializationException($"Cannot serialize {resultValue?.GetType().Name ?? "null"} as Ulid", this);
    }

    protected override System.Ulid ParseLiteral(StringValueNode valueSyntax)
    {
        return System.Ulid.TryParse(valueSyntax.Value, out var ulid)
            ? ulid
            : throw new SerializationException("Invalid Ulid format", this);
    }

    protected override StringValueNode ParseValue(System.Ulid runtimeValue)
    {
        return new StringValueNode(runtimeValue.ToString());
    }

    public override bool TrySerialize(object? runtimeValue, [UnscopedRef] out object? resultValue)
    {
        if (runtimeValue is System.Ulid ulid)
        {
            resultValue = ulid.ToString();
            return true;
        }

        resultValue = null;
        return false;
    }

    public override bool TryDeserialize(object? resultValue, [UnscopedRef] out object? runtimeValue)
    {
        if (resultValue is string s && System.Ulid.TryParse(s, out var ulid))
        {
            runtimeValue = ulid;
            return true;
        }

        runtimeValue = null;
        return false;
    }
}
