using System;
using GearTrack.Domain.Common; // Tutaj zakładam, że znajduje się Twój BaseDomainEvent

namespace GearTrack.Domain.EquipmentManagement.Events;

/// <summary>
/// Zdarzenie emitowane po udanej rejestracji nowego sprzętu w systemie.
/// </summary>
public record EquipmentRegisteredEvent(
    Guid EquipmentId,
    string Name,
    string SerialNumber
) : BaseDomainEvent;


/// <summary>
/// Zdarzenie emitowane, gdy sprzęt zostaje przypisany/wypożyczony użytkownikowi.
/// </summary>
public record EquipmentLoanedEvent(
    Guid EquipmentId,
    Guid AssignedToUserId
) : BaseDomainEvent;


/// <summary>
/// Zdarzenie emitowane po zwrocie sprzętu. 
/// Przekazujemy PreviousUserId, aby system wiedział, od kogo sprzęt wrócił
/// (przydatne np. do historii wypożyczeń lub rozliczeń).
/// </summary>
public record EquipmentReturnedEvent(
    Guid EquipmentId,
    Guid PreviousUserId
) : BaseDomainEvent;


/// <summary>
/// Zdarzenie emitowane, gdy sprzęt trafia do naprawy.
/// Zawiera powód usterki, co może wyzwolić proces np. w module Maintenance (Serwis).
/// </summary>
public record EquipmentSentToMaintenanceEvent(
    Guid EquipmentId,
    string Reason
) : BaseDomainEvent;