using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Domain.Parties;

public class ContactPerson : BaseEntity
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string FullName => $"{FirstName} {LastName}";
    public string? Position { get; private set; }   
    public string Email { get; private set; }
    public string? Phone { get; private set; }
    public bool IsPrimary { get; private set; }

    private ContactPerson() { }

    public ContactPerson(
        string firstName, string lastName,
        string email, string? phone = null,
        string? position = null, bool isPrimary = false)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Position = position;
        IsPrimary = isPrimary;
    }

    public static Result<ContactPerson> Create(
        string firstName, string lastName,
        string email, string? phone = null,
        string? position = null)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure<ContactPerson>("First name is required.");
        if (string.IsNullOrWhiteSpace(lastName))
            return Result.Failure<ContactPerson>("Last name is required.");
        if (string.IsNullOrWhiteSpace(email))
            return Result.Failure<ContactPerson>("Email is required.");

        return Result.Success(new ContactPerson(firstName, lastName, email, phone, position));
    }

    // Używane przez Company przy zarządzaniu primary
    internal ContactPerson WithIsPrimary(bool isPrimary) =>
        new(FirstName, LastName, Email, Phone, Position, isPrimary) { Id = this.Id };

    public Result Update(string firstName, string lastName, string? phone, string? position)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure("First name cannot be empty.");
        if (string.IsNullOrWhiteSpace(lastName))
            return Result.Failure("Last name cannot be empty.");

        FirstName = firstName;
        LastName = lastName;
        Phone = phone;
        Position = position;
        return Result.Success();
    }
}