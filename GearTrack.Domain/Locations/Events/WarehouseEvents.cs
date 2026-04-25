using GearTrack.Domain.Common.Interfaces;
using GearTrack.Domain.Common.ValueObjects;

namespace GearTrack.Domain.Locations.Events;

/// <summary>
/// Event emitted when a new warehouse is created.
/// </summary>
public record WarehouseCreatedEvent(
    Guid WarehouseId,
    string Name,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when a warehouse is renamed.
/// </summary>
public record WarehouseRenamedEvent(
    Guid WarehouseId,
    string OldName,
    string NewName,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when a warehouse is relocated to a new address.
/// </summary>
public record WarehouseRelocatedEvent(
    Guid WarehouseId,
    Address PreviousAddress,
    Address NewAddress,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when a warehouse is closed and no longer operational.
/// </summary>
public record WarehouseClosedEvent(
    Guid WarehouseId,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when a previously closed warehouse is reactivated.
/// </summary>
public record WarehouseReactivatedEvent(
    Guid WarehouseId,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Event emitted when the maximum equipment capacity of a warehouse is updated.
/// </summary>
public record WarehouseCapacityUpdatedEvent(
    Guid WarehouseId,
    int NewCapacity,
    Guid TenantId
) : BaseDomainEvent(TenantId);