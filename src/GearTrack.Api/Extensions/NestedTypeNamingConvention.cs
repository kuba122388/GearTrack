using HotChocolate.Types.Descriptors;

namespace GearTrack.Api.Extensions;

public class NestedTypeNamingConvention : DefaultNamingConventions
{
    public override string GetTypeName(Type type)
    {
        if (type.DeclaringType is not null &&
            type.DeclaringType.IsAbstract &&
            type.DeclaringType.IsSealed)
        {
            var chain = new List<string>();
            var current = type;
            while (current.DeclaringType is not null)
            {
                chain.Insert(0, current.Name);
                current = current.DeclaringType;
            }
            chain.Insert(0, current.Name);
            return string.Concat(chain);
        }

        return base.GetTypeName(type);
    }
}