using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.CustomAttributes.Enums;

namespace GearTrack.Domain.CustomAttributes;

/// <summary>
/// Stores the actual value of a custom attribute for a specific entity instance.
/// E.g. Employee X -> Blood Type = "A+"
/// </summary>
public class CustomAttributeValue : BaseEntity
{
    public Guid DefinitionId { get; private set; }        // FK to CustomAttributeDefinition
    public Guid EntityId { get; private set; }            // e.g. Employee.Id
    public string EntityType { get; private set; }        // e.g. "Employee"
    public string Value { get; private set; }             // always stored as string, cast on read

    private CustomAttributeValue() { }

    public static Result<CustomAttributeValue> Create(
        Guid definitionId,
        Guid entityId,
        string entityType,
        string value,
        CustomAttributeDefinition definition)
    {
        if (definition.IsRequired && string.IsNullOrWhiteSpace(value))
            return Result.Failure<CustomAttributeValue>($"Attribute '{definition.DisplayLabel}' is required.");

        if (definition.FieldType == AttributeFieldType.Select
            && !definition.AllowedValues.Contains(value))
            return Result.Failure<CustomAttributeValue>(
                $"Value '{value}' is not allowed for attribute '{definition.DisplayLabel}'.");

        return Result.Success(new CustomAttributeValue
        {
            Id = Guid.NewGuid(),
            DefinitionId = definitionId,
            EntityId = entityId,
            EntityType = entityType,
            Value = value
        });
    }

    public Result Update(string newValue, CustomAttributeDefinition definition)
    {
        if (definition.IsRequired && string.IsNullOrWhiteSpace(newValue))
            return Result.Failure($"Attribute '{definition.DisplayLabel}' cannot be empty.");

        if (definition.FieldType == AttributeFieldType.Select
            && !definition.AllowedValues.Contains(newValue))
            return Result.Failure($"Value '{newValue}' is not allowed.");

        Value = newValue;
        return Result.Success();
    }
}