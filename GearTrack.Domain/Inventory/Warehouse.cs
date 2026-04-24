using CSharpFunctionalExtensions;
using GearTrack.Domain.Common;
using GearTrack.Domain.Common.ValueObjects; // Używamy naszego Value Objectu
using System;

namespace GearTrack.Domain.Locations;

public class Warehouse : AggregateRoot
{
    public string Name { get; private set; }

    // Używamy typu Address zamiast string!
    public Address LocationAddress { get; private set; }

    private Warehouse() { }

    private Warehouse(Guid id, string name, Address locationAddress)
    {
        Id = id;
        Name = name;
        LocationAddress = locationAddress;
    }

    public static Result<Warehouse> Create(string name, Address locationAddress)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Warehouse>("Nazwa magazynu jest wymagana.");

        // Obiekt Address, który tu trafia, został już zwalidowany podczas swojego Create()
        return Result.Success(new Warehouse(Guid.NewGuid(), name, locationAddress));
    }

    // Metoda biznesowa: przeniesienie magazynu w inne miejsce
    public Result Relocate(Address newAddress)
    {
        LocationAddress = newAddress;

        // Możemy tu wysłać zdarzenie np:
        // AddDomainEvent(new WarehouseRelocatedEvent(Id, newAddress));

        return Result.Success();
    }
}