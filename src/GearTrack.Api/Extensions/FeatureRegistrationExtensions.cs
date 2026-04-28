using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace GearTrack.Application.Extensions;

public static class FeatureRegistrationExtensions
{
    public static IServiceCollection AddFeatures(
        this IServiceCollection services,
        params Assembly[] assemblies)
    {
        var handlerTypes = assemblies
            .SelectMany(a => a.GetTypes())
            // szukamy static klas z [Feature]
            .Where(t => t.IsAbstract && t.IsSealed) // static class w IL = abstract + sealed
            .Where(t => t.GetCustomAttribute<FeatureAttribute>() is not null)
            // wyciągamy zagnieżdżone Handlery
            .SelectMany(t => t.GetNestedTypes())
            .Where(t => t.Name == "Handler");

        foreach (var handlerType in handlerTypes)
        {
            var feature = handlerType.DeclaringType!
                .GetCustomAttribute<FeatureAttribute>()!;

            services.Add(new ServiceDescriptor(handlerType, handlerType, feature.Lifetime));
        }

        return services;
    }
}