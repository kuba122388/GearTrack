namespace GearTrack.Domain.Loans.Enums;

/// <summary>
/// Status GŁÓWNEGO kontraktu wypożyczenia (Aggregate Root).
/// Jest on wyliczany dynamicznie na podstawie elementów w środku.
/// </summary>
public enum LoanStatus
{
    Active = 1,            // Wszystkie przedmioty są u klienta (Wypożyczenie trwa)
    PartiallyReturned = 2, // Klient oddał część sprzętu, ale nie cały
    Overdue = 3,           // Termin zwrotu minął (przynajmniej dla części sprzętu)
    Closed = 4             // Cały sprzęt z koszyka został zwrócony (Dawne "Returned")
}