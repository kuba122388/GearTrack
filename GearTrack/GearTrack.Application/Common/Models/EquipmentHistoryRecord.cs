using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Application.Common.Models;


// To NIE jest Aggregate Root, to tylko płaska struktura do wyświetlania historii
public class EquipmentHistoryRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid EquipmentId { get; init; }
    public DateTime OccurredOn { get; init; }

    // Np. "Wypożyczenie", "Serwis", "Rejestracja"
    public string EventType { get; init; }

    // Np. "Sprzęt wypożyczono pracownikowi Jan Kowalski"
    public string Description { get; init; }

    // Kto fizycznie kliknął przycisk w systemie (ID administratora/magazyniera)
    public Guid? TriggeredByUserId { get; init; }
}