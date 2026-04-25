using GearTrack.Domain.Common.Interfaces;
namespace GearTrack.Domain.EquipmentManagement.Events;

/// <summary>
/// Event emitted after a new piece of equipment has been successfully registered in the system.
/// </summary>
public record EquipmentRegisteredEvent(
    Guid EquipmentId,
    string Name,
    string SerialNumber,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when equipment is assigned or loaned to a user.
/// </summary>
public record EquipmentLoanedEvent(
    Guid EquipmentId,
    Guid AssignedToUserId,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when equipment is returned by a user.
/// </summary>
public record EquipmentReturnedEvent(
    Guid EquipmentId,
    Guid PreviousUserId,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when equipment is sent for maintenance or repair.
/// </summary>
public record EquipmentSentToMaintenanceEvent(
    Guid EquipmentId,
    string Reason,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when equipment fails an inspection review.
/// </summary>
public record EquipmentFailedInspectionEvent(
    Guid EquipmentId,
    string Reason,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when equipment is permanently retired from service.
/// </summary>
public record EquipmentRetiredEvent(
    Guid EquipmentId,
    string Reason,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when equipment is transferred to a different warehouse.
/// </summary>
public record EquipmentTransferredEvent(
    Guid EquipmentId,
    Guid PreviousWarehouseId,
    Guid TargetWarehouseId,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when equipment details such as name are updated.
/// </summary>
public record EquipmentDetailsUpdatedEvent(
    Guid EquipmentId,
    string NewName,
    Guid TenantId
) : BaseDomainEvent(TenantId);