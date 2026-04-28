// ValueObjects/Contact.cs
using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Enums;

namespace GearTrack.Domain.Common.ValueObjects;

public class Contact : ValueObject
{
    public ContactType Type { get; }   // Email, Phone, Website, Social...
    public string Value { get; }
    public string? Label { get; }      // np. "praca", "prywatny"
    public bool IsPrimary { get; init; }
    private Contact() { }

    private Contact(ContactType type, string value, string? label)
    {
        Type = type;
        Value = value;
        Label = label;
    }

    public static Result<Contact> Create(ContactType type, string value, string? label = null)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Result.Failure<Contact>("Contact value cannot be empty.");

        return Result.Success(new Contact(type, value, label));
    }

    public Contact WithIsPrimary(bool isPrimary) =>
        new Contact(Type, Value, Label) { IsPrimary = isPrimary };

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Type;
        yield return Value.ToLowerInvariant();
    }
}

