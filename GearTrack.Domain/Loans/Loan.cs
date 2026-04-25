using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.ValueObjects;
using GearTrack.Domain.Loans.Enums;
using GearTrack.Domain.Staff;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GearTrack.Domain.Loans;

public class Loan : AggregateRoot
{
    public Guid BorrowerId { get; private set; }
    public LoanPeriod Period { get; private set; }
    public Guid? JobSiteId { get; private set; }
    public Guid? OriginatingReservationId { get; private set; }
    public string? Remarks { get; private set; }

    // KLUCZOWE: Lista wypożyczonych przedmiotów
    private readonly List<LoanItem> _items = [];
    public IReadOnlyCollection<LoanItem> Items => _items.AsReadOnly();

    // DYNAMICZNY STATUS: Zamiast settera, status wylicza się na podstawie elementów
    private LoanStatus _status;

    // Właściwość publiczna
    public LoanStatus Status => _status;

    // Metoda wewnętrzna do odświeżania statusu po każdej akcji
    private void RecalculateStatus()
    {
        if (!_items.Any()) _status = LoanStatus.Closed;
        else if (_items.All(i => i.Status == LoanItemStatus.Returned)) _status = LoanStatus.Closed;
        else if (_items.Any(i => i.Status == LoanItemStatus.Overdue)) _status = LoanStatus.Overdue;
        else if (_items.Any(i => i.Status == LoanItemStatus.Returned)) _status = LoanStatus.PartiallyReturned;
        else _status = LoanStatus.Active;
    }

    private Loan() { }

    private Loan(Guid id, Guid borrowerId, LoanPeriod period, Guid? jobSiteId, Guid? reservationId, string? remarks)
    {
        Id = id;
        BorrowerId = borrowerId;
        Period = period;
        JobSiteId = jobSiteId;
        OriginatingReservationId = reservationId;
        Remarks = remarks;
    }

    // ==========================================
    // FACTORY METHOD
    // ==========================================
    public static Result<Loan> Create(
        IEnumerable<Guid> equipmentIds, // Przyjmujemy LISTĘ sprzętu
        Guid borrowerId,
        LoanPeriod period,
        Guid? jobSiteId = null,
        Guid? reservationId = null,
        string? remarks = null)
    {
        var idList = equipmentIds.ToList();
        if (!idList.Any())
            return Result.Failure<Loan>("Cannot create a loan without equipment.");

        if (borrowerId == Guid.Empty)
            return Result.Failure<Loan>("Borrower ID is required.");

        var loan = new Loan(Guid.NewGuid(), borrowerId, period, jobSiteId, reservationId, remarks);

        // Dodajemy elementy do agregatu
        foreach (var eqId in idList)
        {
            loan._items.Add(new LoanItem(eqId));
        }

        // AddDomainEvent(new GroupLoanCreatedEvent(loan.Id, idList, borrowerId, ...));

        return Result.Success(loan);
    }

    // ==========================================
    // BUSINESS LOGIC
    // ==========================================

    /// <summary>
    /// Zwraca pojedynczy przedmiot z całego kontraktu wypożyczenia.
    /// </summary>
    public Result ReturnItem(Guid equipmentId, DateTime returnDate, string? returnRemarks = null)
    {
        var item = _items.SingleOrDefault(i => i.EquipmentId == equipmentId);

        if (item == null)
            return Result.Failure($"Equipment {equipmentId} is not part of this loan.");

        if (returnDate < Period.StartDate)
            return Result.Failure("Return date cannot be earlier than the start date.");

        var itemResult = item.Return(returnDate, returnRemarks);
        if (itemResult.IsFailure) return itemResult;

        // Jeśli po tym zwrocie wszystkie przedmioty są zwrócone, zamykamy cały kontrakt
        if (Status == LoanStatus.Closed)
        {
            // AddDomainEvent(new LoanFullyClosedEvent(Id, BorrowerId));
        }
        else
        {
            // AddDomainEvent(new LoanItemReturnedEvent(Id, equipmentId, BorrowerId));
        }

        return Result.Success();
    }

    /// <summary>
    /// Ustawia status elementów na Overdue, jeśli minął termin.
    /// </summary>
    public Result CheckForOverdue(DateTime currentDate)
    {
        if (Status == LoanStatus.Closed)
            return Result.Success();

        if (currentDate <= Period.ExpectedReturnDate)
            return Result.Failure("The expected return date has not passed yet.");

        bool anyChanged = false;
        foreach (var item in _items.Where(i => i.Status == LoanItemStatus.Active))
        {
            item.MarkAsOverdue();
            anyChanged = true;
        }

        if (anyChanged)
        {
            // AddDomainEvent(new LoanOverdueEvent(Id, ...));
        }

        return Result.Success();
    }
}