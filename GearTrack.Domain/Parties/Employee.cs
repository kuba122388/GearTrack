using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.ValueObjects;
using System;

namespace GearTrack.Domain.Staff;

// PRACOWNIK - Aggregate Root
public class Employee : AggregateRoot
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string EmployeeNumber { get; private set; }
    public bool IsActive { get; private set; }
    public Address LocationAddress { get; private set; }
    private Employee() { }

    private Employee(Guid id, string firstName, string lastName, string employeeNumber)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        EmployeeNumber = employeeNumber;
        IsActive = true;
    }

    public static Result<Employee> Create(string firstName, string lastName, string employeeNumber)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return Result.Failure<Employee>("First name and last name are required.");

        return Result.Success(new Employee(Guid.NewGuid(), firstName, lastName, employeeNumber));
    }

    public Result Relocate(Address newAddress)
    {
        LocationAddress = newAddress;

        // Możemy tu wysłać zdarzenie np:
        // AddDomainEvent(new WarehouseRelocatedEvent(Id, newAddress));

        return Result.Success();
    }
}