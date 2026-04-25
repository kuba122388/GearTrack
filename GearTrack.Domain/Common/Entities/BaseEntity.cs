using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Interfaces;
using GearTrack.Domain.CustomAttributes;

namespace GearTrack.Domain.Common.Entities;

public abstract class BaseEntity : ITenantEntity, IEquatable<BaseEntity>
{
    public Guid Id { get; protected set; }
    public Guid TenantId { get; protected set; }

    private readonly List<CustomAttributeValue> _customAttributes = [];
    public IReadOnlyCollection<CustomAttributeValue> CustomAttributes => _customAttributes.AsReadOnly();

    public Result SetCustomAttribute(CustomAttributeDefinition definition, string value)
    {
        var currentEntityType = this.GetType().Name;

        if (definition.EntityType != currentEntityType)
            return Result.Failure($"Definicja atrybutu '{definition.Name}' nie jest przeznaczona dla typu {currentEntityType}.");

        var existingAttribute = _customAttributes.FirstOrDefault(a => a.DefinitionId == definition.Id);

        if (existingAttribute != null)
        {
            return existingAttribute.Update(value, definition);
        }
        else
        {
            var newAttributeResult = CustomAttributeValue.Create(
                definitionId: definition.Id,
                entityId: this.Id,
                entityType: currentEntityType,
                value: value,
                definition: definition);

            if (newAttributeResult.IsFailure)
                return Result.Failure(newAttributeResult.Error);

            _customAttributes.Add(newAttributeResult.Value);
            return Result.Success();
        }
    }

    public Result RemoveCustomAttribute(CustomAttributeDefinition definition)
    {
        var existingAttribute = _customAttributes.FirstOrDefault(a => a.DefinitionId == definition.Id);

        if (existingAttribute == null)
            return Result.Success();

        if (definition.IsRequired)
            return Result.Failure($"Nie można usunąć wartości, ponieważ pole '{definition.DisplayLabel}' jest wymagane.");

        _customAttributes.Remove(existingAttribute);
        return Result.Success();
    }

    public bool Equals(BaseEntity? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Id == other.Id;
    }

    public override bool Equals(object? obj)
    {
        return obj is BaseEntity entity && Equals(entity);
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }

    public static bool operator ==(BaseEntity? left, BaseEntity? right)
    {
        if (left is null && right is null) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(BaseEntity? left, BaseEntity? right)
    {
        return !(left == right);
    }
}