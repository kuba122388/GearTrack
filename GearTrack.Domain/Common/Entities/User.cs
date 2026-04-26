using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Interfaces;
using GearTrack.Domain.Common.ValueObjects;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using System.Text;

namespace GearTrack.Domain.Common.Entities;

public class User : IdentityUser, IEquatable<User>, ITenantEntity,IHasAddresses,IPerson
{
    public override string? Email { get; set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsEmailConfirmed { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsDeleted { get; private set; }

    public AddressCollection Addresses { get; private set; } = new();

    public ContactCollection Contacts { get; private set; } = new();

    public Result AddContact(Contact contact) => Contacts.Add(contact);
    public Result RemoveContact(Contact contact) => Contacts.Remove(contact);
    public Result SetPrimaryContact(Contact contact) => Contacts.SetPrimary(contact);
    public Result ReplaceContact(Contact old, Contact @new) => Contacts.Replace(old, @new);

    public Guid TenantId { get; private set; }


    protected User() { }

    public User(string email, string firstName, string lastName, string? city = null, bool isActive = true)
    {
        new MailAddress(email);

        Email = email;
        UserName = email; // Identity wymaga unikalnego UserName, więc używamy emaila
        FirstName = firstName;
        LastName = lastName;
        IsActive = isActive;
        CreatedAt = DateTime.UtcNow;
    }

    // Address delegation
    public Result AddAddress(Address address) => Addresses.Add(address);
    public Result RemoveAddress(Address address) => Addresses.Remove(address);
    public Result SetPrimaryAddress(Address address) => Addresses.SetPrimary(address);
    public Result ReplaceAddress(Address old, Address @new) => Addresses.Replace(old, @new);

    public void UpdateProfile(string firstName, string lastName, string? city)
    {
        // Agregat sam pilnuje swoich reguł!
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Nie można zmienić imienia na puste.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Nie można zmienić nazwiska na puste.");

        if (!IsActive)
            throw new InvalidOperationException("Nie można edytować profilu zablokowanego użytkownika.");

        FirstName = firstName;
        LastName = lastName;
    }

    public void DeactivateAccount()
    {
        if (!IsActive) return; // Jeśli już jest nieaktywny, nic nie robimy

        IsActive = false;
        // Tutaj w przyszłości mógłbyś np. dodać zdarzenie domenowe (Domain Event)
        // _domainEvents.Add(new UserDeactivatedEvent(this.Id));
    }

    // Implementation of the equity
    public bool Equals(User? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;

        return Id == other.Id;
    }

    public override bool Equals(object? obj) => obj is User user && Equals(user);

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(User? left, User? right)
    {
        if (left is null && right is null) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(User? left, User? right) => !(left == right);

}
