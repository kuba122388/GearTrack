using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.ValueObjects;
using GearTrack.Domain.EquipmentManagement.Events;
using GearTrack.Domain.Inventory.Enums;
using System;

namespace GearTrack.Domain.Inventory.Entities;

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

    public bool HasValidInspection =>_inspections.Any(i => i.Passed && i.ValidUntil >= DateTime.UtcNow);

    public TechnicalInspection? LatestInspection =>_inspections.OrderByDescending(i => i.InspectionDate).FirstOrDefault();

    private readonly List<EquipmentImage> _images = [];
    public IReadOnlyCollection<EquipmentImage> Images => _images.AsReadOnly();

    private Equipment() { }

    private Equipment(Guid id, string name, Guid manufacturerId, string serialNumber,TrackingCode assetCode)
    {
        Id = id;
        Name = name;
        ManufacturerId = manufacturerId;
        SerialNumber = serialNumber;
        Status = EquipmentStatus.Available;
        AssetCode = assetCode;
    }

    public static Result<Equipment> Create(string name, Guid manufacturerId, string serialNumber,TrackingCode assetCode)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Equipment>("Equipment name cannot be empty.");

        if (string.IsNullOrWhiteSpace(serialNumber))
            return Result.Failure<Equipment>("Serial number is required.");

        if (manufacturerId == Guid.Empty)
            return Result.Failure<Equipment>("A valid manufacturer assignment is required.");

        var equipment = new Equipment(Guid.NewGuid(), name, manufacturerId, serialNumber,assetCode);

        equipment.AddDomainEvent(new EquipmentRegisteredEvent(equipment.Id, name, serialNumber, equipment.TenantId));

        return Result.Success(equipment);
    }

    // Business logic
    public Result MarkAsLoaned(Guid userId)
    {
        if (!HasValidInspection)
            return Result.Failure("Equipment cannot be loaned without a valid inspection.");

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

    public Result RecordInspection(DateTime date, DateTime validUntil, string inspectorName, bool passed, string? notes,string failedReason)
    {
        if (date > DateTime.UtcNow)
            return Result.Failure("Inspection date cannot be in the future.");

        var inspection = new TechnicalInspection(date, validUntil, inspectorName, passed, notes,failedReason);
        _inspections.Add(inspection);

        if (!passed)
        {
            Status = EquipmentStatus.InMaintenance;
            AddDomainEvent(new EquipmentFailedInspectionEvent(Id,failedReason,TenantId));
        }

        return Result.Success();
    }

    public Result Retire(string reason)
    {
        if (Status == EquipmentStatus.Loaned)
            return Result.Failure("Cannot retire equipment that is currently loaned.");

        Status = EquipmentStatus.Retired;
        AssignedToUserId = null;
        AddDomainEvent(new EquipmentRetiredEvent(Id, reason, TenantId));
        return Result.Success();
    }

    public Result TransferToWarehouse(Guid targetWarehouseId)
    {
        if (Status == EquipmentStatus.Loaned)
            return Result.Failure("Cannot transfer equipment that is currently loaned.");
        if (targetWarehouseId == CurrentWarehouseId)
            return Result.Failure("Equipment is already in this warehouse.");

        var previousWarehouseId = CurrentWarehouseId;
        CurrentWarehouseId = targetWarehouseId;
        AddDomainEvent(new EquipmentTransferredEvent(Id, previousWarehouseId, targetWarehouseId, TenantId));
        return Result.Success();
    }

    public Result UpdateDetails(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            return Result.Failure("Name cannot be empty.");

        Name = newName;
        AddDomainEvent(new EquipmentDetailsUpdatedEvent(Id, newName, TenantId));
        return Result.Success();
    }

    public Result AddImage(Guid systemFileId, bool isMain = false)
    {
        if (systemFileId == Guid.Empty)
            return Result.Failure("File ID cannot be empty.");

        // Jeśli to pierwsze zdjęcie, automatycznie staje się głównym
        if (_images.Count == 0)
            isMain = true;

        var newImage = new EquipmentImage(systemFileId, isMain);

        if (isMain)
        {
            // Zdejmujemy flagę "Main" z innych zdjęć
            foreach (var img in _images.Where(i => i.IsMain))
            {
                img.RemoveAsMain();
            }
        }

        _images.Add(newImage);

        // Opcjonalnie: AddDomainEvent(new EquipmentImageAddedEvent(...));

        return Result.Success();
    }

    public Result SetMainImage(Guid systemFileId)
    {
        var targetImage = _images.FirstOrDefault(i => i.SystemFileId == systemFileId);
        if (targetImage is null)
            return Result.Failure("Image not found in this equipment.");

        foreach (var img in _images)
        {
            if (img.SystemFileId == systemFileId)
                img.SetAsMain();
            else
                img.RemoveAsMain();
        }

        return Result.Success();
    }

    public Result RemoveImage(Guid systemFileId)
    {
        var targetImage = _images.FirstOrDefault(i => i.SystemFileId == systemFileId);
        if (targetImage is null)
            return Result.Failure("Image not found in this equipment.");

        _images.Remove(targetImage);

        // Jeśli usunęliśmy główne zdjęcie, przypiszmy flagę innemu (jeśli jakieś zostało)
        if (targetImage.IsMain && _images.Count > 0)
        {
            _images.First().SetAsMain();
        }

        // Opcjonalnie: AddDomainEvent(new EquipmentImageRemovedEvent(...));
        // Ten event mógłby wyzwolić fizyczne usunięcie SystemFile z dysku!

        return Result.Success();
    }


}