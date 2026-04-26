// Interfaces/IHasContacts.cs — analogicznie do IHasAddresses
using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.ValueObjects;

namespace GearTrack.Domain.Common.Interfaces;

public interface IHasContacts
{
    ContactCollection Contacts { get; }
    Result AddContact(Contact contact) => Contacts.Add(contact);
    Result RemoveContact(Contact contact) => Contacts.Remove(contact);
    Result SetPrimaryContact(Contact contact) => Contacts.SetPrimary(contact);
    Result ReplaceContact(Contact old, Contact @new) => Contacts.Replace(old, @new);
}