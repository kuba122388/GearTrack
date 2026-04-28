// Common/ContactCollection.cs
using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.ValueObjects;

namespace GearTrack.Domain.Common;

public sealed class ContactCollection
{
    private readonly List<Contact> _contacts = [];

    public IReadOnlyCollection<Contact> Contacts => _contacts.AsReadOnly();
    public Contact? PrimaryContact => _contacts.FirstOrDefault(c => c.IsPrimary);
    public bool HasAny => _contacts.Any();

    public ContactCollection() { }
    public Result Add(Contact contact)
    {
        if (_contacts.Any(c => c == contact))
            return Result.Failure("This contact already exists.");

        if (!_contacts.Any() || contact.IsPrimary)
            DemoteAllToNonPrimary();

        var toAdd = !_contacts.Any() ? contact.WithIsPrimary(true) : contact;
        _contacts.Add(toAdd);
        return Result.Success();
    }

    public Result Remove(Contact contact)
    {
        if (!_contacts.Contains(contact))
            return Result.Failure("Contact not found.");

        _contacts.Remove(contact);

        if (contact.IsPrimary && _contacts.Any())
            _contacts[0] = _contacts[0].WithIsPrimary(true);

        return Result.Success();
    }

    public Result SetPrimary(Contact contact)
    {
        if (!_contacts.Contains(contact))
            return Result.Failure("Contact not found.");

        var updated = _contacts.Select(c => c.WithIsPrimary(c == contact)).ToList();
        _contacts.Clear();
        _contacts.AddRange(updated);
        return Result.Success();
    }

    public Result Replace(Contact oldContact, Contact newContact)
    {
        var index = _contacts.IndexOf(oldContact);
        if (index == -1)
            return Result.Failure("Contact to replace not found.");

        _contacts[index] = newContact.WithIsPrimary(oldContact.IsPrimary);
        return Result.Success();
    }

    private void DemoteAllToNonPrimary()
    {
        var demoted = _contacts.Select(c => c.WithIsPrimary(false)).ToList();
        _contacts.Clear();
        _contacts.AddRange(demoted);
    }
}