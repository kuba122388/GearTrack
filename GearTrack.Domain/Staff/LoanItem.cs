using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Loans.Enums;

namespace GearTrack.Domain.Staff;

public class LoanItem : BaseEntity // Zakładam, że masz klasę bazową Entity dla encji wewnętrznych
{
    public Guid EquipmentId { get; private set; }
    public LoanItemStatus Status { get; private set; } // Osobny status dla pojedynczej sztuki!
    public DateTime? ActualReturnDate { get; private set; }
    public string? Remarks { get; private set; }

    private LoanItem()
    {
    }

    internal LoanItem(Guid equipmentId)
    {
        EquipmentId = equipmentId;
        Status = LoanItemStatus.Active;
    }

    internal Result Return(DateTime returnDate, string? remarks)
    {
        if (Status != LoanItemStatus.Active && Status != LoanItemStatus.Overdue)
            return Result.Failure("This item is already returned.");

        Status = LoanItemStatus.Returned;
        ActualReturnDate = returnDate;
        Remarks = remarks;

        return Result.Success();
    }

    internal void MarkAsOverdue()
    {
        if (Status == LoanItemStatus.Active)
            Status = LoanItemStatus.Overdue;
    }
}