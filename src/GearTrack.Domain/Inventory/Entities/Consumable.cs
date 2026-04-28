using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Domain.Inventory.Entities;

public class Consumable : AggregateRoot
{
    public string Name { get; private set; } // np. "Tarcza do cięcia metalu 125mm"
    public string SKU { get; private set; }   // Kod produktu
    public string UnitOfMeasure { get; private set; } // np. "Sztuki", "Pudełka", "Kg"
    public string Category { get; private set; }
    public decimal CurrentStock { get; private set; } // np. 150.5
    public decimal MinimumStockLevel { get; private set; } // np. 20 (alarm, żeby zamówić)

    // Zamiast Loan, robimy "Wydanie"
    public Result Consume(decimal quantity, Guid jobSiteId, Guid workerId)
    {
        if (CurrentStock < quantity) return Result.Failure("Brak wystarczającej ilości w magazynie!");
        CurrentStock -= quantity;

        // Zapisujemy w logach (AuditTrail), że np. 10 tarcz poszło na Budowę X
        return Result.Success();
    }

    public Result Restock(decimal quantity, decimal unitPrice)
    {
        if (quantity <= 0) return Result.Failure("Ilość dostawy musi być większa niż zero.");

        CurrentStock += quantity;
        // Opcjonalnie: można tu wyliczać średnią cenę zakupu, 
        // żeby wiedzieć ile dokładnie kosztuje wydanie jednej tarczy na budowę.

        return Result.Success();
    }
}