using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.ValueObjects;
using GearTrack.Domain.Loans.Enums;
using System;

namespace GearTrack.Domain.Loans;


public class Reservation : AggregateRoot
{
    public Guid EquipmentId { get; private set; }
    public Guid BorrowerId { get; private set; }
    public LoanPeriod PlannedPeriod { get; private set; }
    public ReservationStatus Status { get; private set; }

    private Reservation() { }

    private Reservation(Guid id, Guid equipmentId, Guid borrowerId, LoanPeriod period)
    {
        Id = id;
        EquipmentId = equipmentId;
        BorrowerId = borrowerId;
        PlannedPeriod = period;
        Status = ReservationStatus.Pending;
    }

    public static Result<Reservation> Create(Guid equipmentId, Guid borrowerId, LoanPeriod period)
    {
        // Validation logic here (e.g., check if equipment is not already reserved)
        return Result.Success(new Reservation(Guid.NewGuid(), equipmentId, borrowerId, period));
    }

    public Result Cancel()
    {
        if (Status == ReservationStatus.Completed)
            return Result.Failure("Cannot cancel an already completed reservation.");

        Status = ReservationStatus.Cancelled;
        return Result.Success();
    }

    public void MarkAsFulfilled() => Status = ReservationStatus.Completed;
}