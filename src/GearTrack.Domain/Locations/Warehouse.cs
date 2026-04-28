using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.ValueObjects;
using GearTrack.Domain.Locations.Events;
using GearTrack.Domain.Locations.Enums;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.Interfaces;
using GearTrack.Domain.Common.ValueObjectCollections;

namespace GearTrack.Domain.Locations;

public class Warehouse : AggregateRoot,IHasAddresses
{
    public string Name { get; private set; }
    public WarehouseStatus Status { get; private set; }
    public int? Capacity { get; private set; } // max number of equipment items

    private readonly List<WarehouseZone> _zones = [];
    public IReadOnlyCollection<WarehouseZone> Zones => _zones.AsReadOnly();
    public AddressCollection Addresses { get; private set; } = new();

    private Warehouse() { }

    private Warehouse(Guid id, string name, int? capacity)
    {
        Id = id;
        Name = name;
        Status = WarehouseStatus.Active;
        Capacity = capacity;
    }

    public static Result<Warehouse> Create(string name, int? capacity = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Warehouse>("Warehouse name is required.");

        if (capacity.HasValue && capacity <= 0)
            return Result.Failure<Warehouse>("Capacity must be a positive number.");

        var warehouse = new Warehouse(Guid.NewGuid(), name, capacity);
        warehouse.AddDomainEvent(new WarehouseCreatedEvent(warehouse.Id, name, warehouse.TenantId));
        return Result.Success(warehouse);
    }

    // Rename warehouse
    public Result Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            return Result.Failure("Warehouse name cannot be empty.");

        var oldName = Name;
        Name = newName;
        AddDomainEvent(new WarehouseRenamedEvent(Id, oldName, newName, TenantId));
        return Result.Success();
    }
  

    // Close warehouse — must be empty first
    public Result Close()
    {
        if (Status == WarehouseStatus.Closed)
            return Result.Failure("Warehouse is already closed.");

        Status = WarehouseStatus.Closed;
        AddDomainEvent(new WarehouseClosedEvent(Id, TenantId));
        return Result.Success();
    }

    // Reactivate a closed warehouse
    public Result Reactivate()
    {
        if (Status == WarehouseStatus.Active)
            return Result.Failure("Warehouse is already active.");

        Status = WarehouseStatus.Active;
        AddDomainEvent(new WarehouseReactivatedEvent(Id, TenantId));
        return Result.Success();
    }

    // Update maximum equipment capacity
    public Result UpdateCapacity(int newCapacity)
    {
        if (newCapacity <= 0)
            return Result.Failure("Capacity must be a positive number.");

        Capacity = newCapacity;
        AddDomainEvent(new WarehouseCapacityUpdatedEvent(Id, newCapacity, TenantId));
        return Result.Success();
    }

    // Add a named zone inside the warehouse (e.g. "Rack A", "Cold Storage")
    public Result AddZone(string zoneName)
    {
        if (string.IsNullOrWhiteSpace(zoneName))
            return Result.Failure("Zone name cannot be empty.");

        if (_zones.Any(z => z.Name.Equals(zoneName, StringComparison.OrdinalIgnoreCase)))
            return Result.Failure($"Zone '{zoneName}' already exists in this warehouse.");

        _zones.Add(new WarehouseZone(zoneName));
        return Result.Success();
    }

    // Convenience check for callers (e.g. before transferring equipment here)
    public bool IsActive => Status == WarehouseStatus.Active;

}