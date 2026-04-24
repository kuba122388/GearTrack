using CSharpFunctionalExtensions;
using GearTrack.Domain.Common;
using GearTrack.Domain.Common.ValueObjects;
using GearTrack.Domain.EquipmentManagement.Events;
using GearTrack.Domain.Inventory.Enums;
using System;

namespace GearTrack.Domain.Inventory;

public class Equipment : AggregateRoot
{
    public string Name { get; private set; }
    public string SerialNumber { get; private set; }
    public EquipmentStatus Status { get; private set; }

    public Guid ManufacturerId { get; private set; }
    public Guid? AssignedToUserId { get; private set; }
    public Guid CurrentWarehouseId { get; private set; }
    public TrackingCode AssetCode { get; private set; } 

    private readonly List<TechnicalInspection> _inspections = [];
    public IReadOnlyCollection<TechnicalInspection> Inspections => _inspections.AsReadOnly();
    // 1. Private constructor required by EF Core
    private Equipment() { }

    // 2. Private constructor with initialization logic
    private Equipment(Guid id, string name, Guid manufacturerId, string serialNumber)
    {
        Id = id;
        Name = name;
        ManufacturerId = manufacturerId;
        SerialNumber = serialNumber;
        Status = EquipmentStatus.Available;
    }

    // 3. Factory Method
    // FIX: Accepting 'Guid manufacturerId' instead of 'string manufacturer'
    public static Result<Equipment> Create(string name, Guid manufacturerId, string serialNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Equipment>("Equipment name cannot be empty.");

        if (string.IsNullOrWhiteSpace(serialNumber))
            return Result.Failure<Equipment>("Serial number is required.");

        if (manufacturerId == Guid.Empty)
            return Result.Failure<Equipment>("A valid manufacturer assignment is required.");

        // FIX: Passing manufacturerId correctly to the constructor
        var equipment = new Equipment(Guid.NewGuid(), name, manufacturerId, serialNumber);

        equipment.AddDomainEvent(new EquipmentRegisteredEvent(equipment.Id, name, serialNumber, equipment.TenantId));

        return Result.Success(equipment);
    }

    // ==========================================
    // BUSINESS LOGIC
    // ==========================================

    public Result MarkAsLoaned(Guid userId)
    {
        if (Status != EquipmentStatus.Available)
            return Result.Failure($"Cannot loan equipment '{Name}' because its current status is {Status}.");

        Status = EquipmentStatus.Loaned;
        AssignedToUserId = userId;

        AddDomainEvent(new EquipmentLoanedEvent(Id, userId, TenantId));

        return Result.Success();
    }

    public Result MarkAsReturned()
    {
        if (Status != EquipmentStatus.Loaned)
            return Result.Failure("Only currently loaned equipment can be returned.");

        // FIX: Since we are here, the equipment was definitely loaned, so AssignedToUserId is not null.
        // We use .Value to extract the underlying Guid type and pass it to the event.
        var previousUserId = AssignedToUserId!.Value;

        Status = EquipmentStatus.Available;
        AssignedToUserId = null;

        AddDomainEvent(new EquipmentReturnedEvent(Id, previousUserId, TenantId));

        return Result.Success();
    }

    public Result SendToMaintenance(string reason)
    {
        if (Status == EquipmentStatus.InMaintenance)
            return Result.Failure("Equipment is already in maintenance.");

        Status = EquipmentStatus.InMaintenance;
        AssignedToUserId = null;

        AddDomainEvent(new EquipmentSentToMaintenanceEvent(Id, reason, TenantId));

        return Result.Success();
    }

    public Result RecordInspection(DateTime date, DateTime validUntil, string inspectorName, bool passed, string? notes)
    {
        if (date > DateTime.UtcNow)
            return Result.Failure("Inspection date cannot be in the future.");

        var inspection = new TechnicalInspection(date, validUntil, inspectorName, passed, notes);
        _inspections.Add(inspection);

        // Jeśli przegląd nie przeszedł, możemy od razu zmienić status na awarię!
        if (!passed)
        {
            Status = EquipmentStatus.InMaintenance;
            // AddDomainEvent(new EquipmentFailedInspectionEvent(...));
        }

        return Result.Success();
    }

}