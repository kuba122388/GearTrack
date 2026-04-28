using HotChocolate.Execution.Configuration;
using System.Reflection;

namespace GearTrack.Api.Extensions;

public static class GraphQLExtensions
{
    public static IRequestExecutorBuilder AddAutoRegisteredTypes(
        this IRequestExecutorBuilder builder,
        Assembly assembly)
    {
        // Znajdź wszystkie klasy, które:
        // - nie są abstrakcyjne
        // - mają atrybut [ExtendObjectType]
        var typesToRegister = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract &&
                        t.GetCustomAttributes(typeof(ExtendObjectTypeAttribute), true).Any());

        foreach (var type in typesToRegister)
        {
            // Zarejestruj każdą znalezioną klasę jako rozszerzenie typu
            builder.AddTypeExtension(type);
        }

        return builder;
    }
}