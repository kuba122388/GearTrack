using CSharpFunctionalExtensions;
using GearTrack.Domain.Common;
using GearTrack.Domain.Common.ValueObjects;
using GearTrack.Domain.Loan.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Domain.Loans;

public class Loan : AggregateRoot
{
    public Guid EquipmentId { get; private set; }
    public Guid BorrowerId { get; private set; }
    public LoanPeriod Period { get; private set; }

    public DateTime? ActualReturnDate { get; private set; }
    public LoanStatus Status { get; private set; }
    public string? Remarks { get; private set; } // Uwagi do wypożyczenia (np. stan sprzętu)

    // 1. Prywatny konstruktor wymagany przez Entity Framework
    private Loan() { }

    // 2. Konstruktor inicjalizujący stan
    private Loan(Guid id, Guid equipmentId, Guid borrowerId, LoanPeriod period, string? remarks)
    {
        Id = id;
        EquipmentId = equipmentId;
        BorrowerId = borrowerId;
        Period = period;
        Remarks = remarks;
        Status = LoanStatus.Active;
    }

    // ==========================================
    // FABRYKA
    // ==========================================
    public static Result<Loan> Create(Guid equipmentId, Guid borrowerId, LoanPeriod period, string? remarks = null)
    {
        if (equipmentId == Guid.Empty)
            return Result.Failure<Loan>("ID sprzętu jest wymagane.");

        if (borrowerId == Guid.Empty)
            return Result.Failure<Loan>("ID wypożyczającego jest wymagane.");

        var loan = new Loan(Guid.NewGuid(), equipmentId, borrowerId, period, remarks);

        // Tutaj mógłbyś dodać zdarzenie np:
        // loan.AddDomainEvent(new LoanCreatedEvent(loan.Id, equipmentId, borrowerId));

        return Result.Success(loan);
    }

    // ==========================================
    // LOGIKA BIZNESOWA
    // ==========================================

    /// <summary>
    /// Metoda do rejestrowania zwrotu sprzętu z tego konkretnego wypożyczenia.
    /// </summary>
    public Result Return(DateTime returnDate, string? returnRemarks = null)
    {
        if (Status != LoanStatus.Active && Status != LoanStatus.Overdue)
            return Result.Failure("Można zwrócić tylko aktywne lub opóźnione wypożyczenia.");

        if (returnDate < Period.StartDate)
            return Result.Failure("Data zwrotu nie może być wcześniejsza niż data rozpoczęcia wypożyczenia.");

        ActualReturnDate = returnDate;
        Status = LoanStatus.Returned;

        // Jeśli są jakieś uwagi po zwrocie (np. sprzęt jest uszkodzony), dopisujemy je
        if (!string.IsNullOrWhiteSpace(returnRemarks))
        {
            Remarks = string.IsNullOrWhiteSpace(Remarks)
                ? $"Zwrot: {returnRemarks}"
                : $"{Remarks} | Zwrot: {returnRemarks}";
        }

        // Emitowanie zdarzenia o pomyślnym zamknięciu wypożyczenia
        // AddDomainEvent(new LoanClosedEvent(Id, EquipmentId, BorrowerId));

        return Result.Success();
    }

    /// <summary>
    /// Metoda wywoływana np. przez zadanie w tle (Background Service) 
    /// sprawdzające, czy wypożyczenie nie minęło terminu.
    /// </summary>
    public Result MarkAsOverdue(DateTime currentDate)
    {
        if (Status == LoanStatus.Returned)
            return Result.Failure("Wypożyczenie zostało już zamknięte.");

        if (currentDate <= Period.ExpectedReturnDate)
            return Result.Failure("Termin zwrotu jeszcze nie minął.");

        if (Status != LoanStatus.Overdue)
        {
            Status = LoanStatus.Overdue;
            // AddDomainEvent(new LoanOverdueEvent(Id, EquipmentId, BorrowerId));
        }

        return Result.Success();
    }
}