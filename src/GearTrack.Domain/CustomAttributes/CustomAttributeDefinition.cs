using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.CustomAttributes.Enums;

namespace GearTrack.Domain.CustomAttributes;

/// <summary>
/// Defines a custom attribute template for a given entity type.
/// E.g. "Employee -> Blood Type" or "Equipment -> Certification Required"
/// </summary>
public class CustomAttributeDefinition : AggregateRoot
{
    public string EntityType { get; private set; }   // e.g. "Employee", "Equipment"
    public string Name { get; private set; }          // e.g. "Blood Type"
    public string DisplayLabel { get; private set; }  // shown on form
    public AttributeFieldType FieldType { get; private set; } // Text, Number, Date, Boolean, Select
    public bool IsRequired { get; private set; }
    public string? DefaultValue { get; private set; }
    public string? ReferenceTargetType { get; private set; }
    private readonly List<string> _allowedValues = []; // for Select type
    public IReadOnlyCollection<string> AllowedValues => _allowedValues.AsReadOnly();

    private CustomAttributeDefinition() { }

    public static Result<CustomAttributeDefinition> Create(
        string entityType,
        string name,
        string displayLabel,
        AttributeFieldType fieldType,
        bool isRequired = false,
        string? defaultValue = null)
    {
        if (string.IsNullOrWhiteSpace(entityType))
            return Result.Failure<CustomAttributeDefinition>("Entity type is required.");
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<CustomAttributeDefinition>("Attribute name is required.");

        return Result.Success(new CustomAttributeDefinition
        {
            Id = Guid.NewGuid(),
            EntityType = entityType,
            Name = name,
            DisplayLabel = displayLabel,
            FieldType = fieldType,
            IsRequired = isRequired,
            DefaultValue = defaultValue
        });
    }

    public Result AddAllowedValue(string value)
    {
        if (FieldType != AttributeFieldType.Select)
            return Result.Failure("Allowed values can only be added to Select type attributes.");
        if (_allowedValues.Contains(value))
            return Result.Failure($"Value '{value}' already exists.");

        _allowedValues.Add(value);
        return Result.Success();
    }

    public static Result<CustomAttributeDefinition> CreateReference(
        string entityType,
        string name,
        string displayLabel,
        string referenceTargetType, // Wskazujemy na co to pole patrzy
        bool isRequired = false)
    {
        return Result.Success(new CustomAttributeDefinition
        {
            Id = Guid.NewGuid(),
            EntityType = entityType,
            Name = name,
            DisplayLabel = displayLabel,
            FieldType = AttributeFieldType.EntityReference,
            ReferenceTargetType = referenceTargetType,
            IsRequired = isRequired
        });
    }

}