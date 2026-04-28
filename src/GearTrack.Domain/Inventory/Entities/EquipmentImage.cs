using GearTrack.Domain.Common.Entities;

namespace GearTrack.Domain.Inventory.Entities;

public class EquipmentImage : BaseEntity // Zakładam, że masz taką klasę bazową
{
    // Powiązanie z Twoją encją SystemFile
    public Guid SystemFileId { get; private set; }

    // Dodatkowy kontekst biznesowy - np. czy to główne zdjęcie na liście
    public bool IsMain { get; private set; }

    private EquipmentImage() { } // Dla EF Core

    internal EquipmentImage(Guid systemFileId, bool isMain)
    {
        SystemFileId = systemFileId;
        IsMain = isMain;
    }

    internal void SetAsMain() => IsMain = true;
    internal void RemoveAsMain() => IsMain = false;
}