using GearTrack.Domain.Inventory.Exceptions;

public class EquipmentAlreadyLoanedException : DomainException
{
    // KOD: Zawsze angielski, wielkie litery, podłogi. To jest "klucz" dla frontendu.
    // MESSAGE: Angielski, czysto techniczny, dla programisty czytającego logi.
    public EquipmentAlreadyLoanedException(Guid equipmentId)
        : base("EQUIPMENT_ALREADY_LOANED", $"Equipment with ID '{equipmentId}' is already loaned.")
    {
    }
}