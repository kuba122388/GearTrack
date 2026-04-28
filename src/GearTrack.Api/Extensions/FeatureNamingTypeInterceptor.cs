using HotChocolate.Configuration;
using HotChocolate.Types.Descriptors.Definitions;

public class FeatureNamingTypeInterceptor : TypeInterceptor
{
    private readonly HashSet<string> _processedTypes = new();

    public override void OnBeforeRegisterDependencies(
    ITypeDiscoveryContext discoveryContext,
    DefinitionBase definition)
    {
        var type = discoveryContext.Type.GetType()
            .GetGenericArguments()
            .FirstOrDefault();

        if (type is null) return;
        if (type.DeclaringType is null) return;
        if (!type.DeclaringType.IsAbstract || !type.DeclaringType.IsSealed) return;

        // sprawdź czy static wrapper ma [Feature]
        var hasFeature = type.DeclaringType
            .GetCustomAttributes(inherit: false)
            .Any(a => a.GetType().Name == "FeatureAttribute");

        if (!hasFeature) return; // Igore types without feature

        if (!_processedTypes.Add(type.FullName ?? type.Name)) return;

        var chain = new List<string>();
        var current = type;
        while (current.DeclaringType is not null)
        {
            chain.Insert(0, current.Name);
            current = current.DeclaringType;
        }
        chain.Insert(0, current.Name);
        var newName = string.Concat(chain);

        if (definition is ObjectTypeDefinition objectDef)
            objectDef.Name = newName;
        else if (definition is InputObjectTypeDefinition inputDef)
            inputDef.Name = newName;
    }
}