using System;
using GearTrack.Domain.Common;

namespace GearTrack.Domain.EquipmentManagement.Events;

/// <summary>
/// Zdarzenie emitowane po udanej rejestracji nowego sprzętu w systemie.
/// </summary>
public record EquipmentRegisteredEvent(
    Guid EquipmentId,
    string Name,
    string SerialNumber,
    Guid TenantId // Dodajemy TenantId
) : BaseDomainEvent(TenantId); // Przekazujemy do BaseDomainEvent

/// <summary>
/// Zdarzenie emitowane, gdy sprzęt zostaje przypisany/wypożyczony użytkownikowi.
/// </summary>
public record EquipmentLoanedEvent(
    Guid EquipmentId,
    Guid AssignedToUserId,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Zdarzenie emitowane po zwrocie sprzętu. 
/// </summary>
public record EquipmentReturnedEvent(
    Guid EquipmentId,
    Guid PreviousUserId,
    Guid TenantId
) : BaseDomainEvent(TenantId);

/// <summary>
/// Zdarzenie emitowane, gdy sprzęt trafia do naprawy.
/// </summary>
public record EquipmentSentToMaintenanceEvent(
    Guid EquipmentId,
    string Reason,
    Guid TenantId
) : BaseDomainEvent(TenantId);