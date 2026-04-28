using Microsoft.Extensions.DependencyInjection;

namespace GearTrack.Application.Extensions;

[AttributeUsage(AttributeTargets.Class)]
public sealed class FeatureAttribute : Attribute
{
    public ServiceLifetime Lifetime { get; }

    public FeatureAttribute(ServiceLifetime lifetime = ServiceLifetime.Scoped)
    {
        Lifetime = lifetime;
    }
}