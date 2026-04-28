// GearTrack.Domain.Loans/Client.cs
using CSharpFunctionalExtensions;
using GearTrack.Domain.Common;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.Interfaces;
using GearTrack.Domain.Common.ValueObjectCollections;
using GearTrack.Domain.Common.ValueObjects;
using GearTrack.Domain.Staff.Enums;

namespace GearTrack.Domain.Loans;

public class Client : AggregateRoot, IPerson, IHasAddresses, ITenantEntity
{
    // ── IPerson ────────────────────────────────────────────────
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string FullName => $"{FirstName} {LastName}";

    // ── IHasContacts ───────────────────────────────────────────
    public ContactCollection Contacts { get; private set; } = new();

    // ── IHasAddresses ──────────────────────────────────────────
    public AddressCollection Addresses { get; private set; } = new();

    // ── Własności domenowe ─────────────────────────────────────
    public string? CompanyName { get; private set; }       // null = klient prywatny
    public bool IsCompany => CompanyName is not null;
    public string? TaxId { get; private set; }             // NIP dla firm
    public ClientStatus Status { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public Guid TenantId { get; private set; }

    // ── Historia wypożyczeń (tylko ID — Loan to osobny agregat) ─
    private readonly List<Guid> _loanIds = [];
    public IReadOnlyCollection<Guid> LoanIds => _loanIds.AsReadOnly();

    private readonly List<Guid> _reservationIds = [];
    public IReadOnlyCollection<Guid> ReservationIds => _reservationIds.AsReadOnly();

    // ── Limity biznesowe ───────────────────────────────────────
    public int MaxConcurrentLoans { get; private set; } = 5;
    public int ActiveLoanCount { get; private set; }       // aktualizowane przez domenę

    protected Client() { }

    private Client(Guid id, string firstName, string lastName, string? companyName, string? taxId)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        CompanyName = companyName;
        TaxId = taxId;
        Status = ClientStatus.Active;
        RegisteredAt = DateTime.UtcNow;
    }

    // ── Factory ────────────────────────────────────────────────

    /// <summary>Klient prywatny</summary>
    public static Result<Client> CreateIndividual(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure<Client>("First name is required.");
        if (string.IsNullOrWhiteSpace(lastName))
            return Result.Failure<Client>("Last name is required.");

        return Result.Success(new Client(Guid.NewGuid(), firstName, lastName, null, null));
    }

    /// <summary>Klient firmowy — pełna nazwa firmy + NIP</summary>
    public static Result<Client> CreateCompany(
        string firstName, string lastName,
        string companyName, string taxId)
    {
        if (string.IsNullOrWhiteSpace(companyName))
            return Result.Failure<Client>("Company name is required.");
        if (string.IsNullOrWhiteSpace(taxId))
            return Result.Failure<Client>("Tax ID is required for company clients.");

        var client = new Client(Guid.NewGuid(), firstName, lastName, companyName, taxId);
        return Result.Success(client);
    }

    // ── Delegacja kontaktów ────────────────────────────────────
    public Result AddContact(Contact contact) => Contacts.Add(contact);
    public Result RemoveContact(Contact contact) => Contacts.Remove(contact);
    public Result SetPrimaryContact(Contact contact) => Contacts.SetPrimary(contact);
    public Result ReplaceContact(Contact old, Contact @new) => Contacts.Replace(old, @new);

    // ── Delegacja adresów ──────────────────────────────────────
    public Result AddAddress(Address address) => Addresses.Add(address);
    public Result RemoveAddress(Address address) => Addresses.Remove(address);
    public Result SetPrimaryAddress(Address address) => Addresses.SetPrimary(address);
    public Result ReplaceAddress(Address old, Address @new) => Addresses.Replace(old, @new);

    // ── Logika domenowa ────────────────────────────────────────

    /// <summary>
    /// Sprawdza czy klient może teraz wypożyczyć. 
    /// Wywoływane przed stworzeniem Loan lub Reservation.
    /// </summary>
    public Result CanBorrow()
    {
        if (Status == ClientStatus.Suspended)
            return Result.Failure($"Client '{FullName}' is suspended and cannot borrow equipment.");

        if (Status == ClientStatus.Blacklisted)
            return Result.Failure($"Client '{FullName}' is blacklisted.");

        if (ActiveLoanCount >= MaxConcurrentLoans)
            return Result.Failure(
                $"Client '{FullName}' has reached the maximum of {MaxConcurrentLoans} concurrent loans.");

        return Result.Success();
    }

    /// <summary>Rejestruje nowe wypożyczenie — wywołaj po stworzeniu Loan.</summary>
    public Result RegisterLoan(Guid loanId)
    {
        var canBorrow = CanBorrow();
        if (canBorrow.IsFailure) return canBorrow;

        _loanIds.Add(loanId);
        ActiveLoanCount++;
        return Result.Success();
    }

    /// <summary>Rejestruje zwrot — wywołaj gdy Loan przechodzi w Closed.</summary>
    public Result RegisterReturn(Guid loanId)
    {
        if (!_loanIds.Contains(loanId))
            return Result.Failure("Loan not associated with this client.");

        if (ActiveLoanCount > 0)
            ActiveLoanCount--;

        return Result.Success();
    }

    public Result RegisterReservation(Guid reservationId)
    {
        _reservationIds.Add(reservationId);
        return Result.Success();
    }

    public Result UpdateProfile(string firstName, string lastName, string? companyName = null)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure("First name cannot be empty.");
        if (string.IsNullOrWhiteSpace(lastName))
            return Result.Failure("Last name cannot be empty.");

        FirstName = firstName;
        LastName = lastName;

        if (IsCompany && companyName is not null)
            CompanyName = companyName;

        return Result.Success();
    }

    public Result Suspend(string reason)
    {
        if (Status == ClientStatus.Blacklisted)
            return Result.Failure("Cannot suspend a blacklisted client.");

        Status = ClientStatus.Suspended;
        // AddDomainEvent(new ClientSuspendedEvent(Id, reason, TenantId));
        return Result.Success();
    }

    public Result Reinstate()
    {
        if (Status != ClientStatus.Suspended)
            return Result.Failure("Only suspended clients can be reinstated.");

        Status = ClientStatus.Active;
        return Result.Success();
    }

    public Result Blacklist(string reason)
    {
        if (ActiveLoanCount > 0)
            return Result.Failure("Cannot blacklist a client with active loans.");

        Status = ClientStatus.Blacklisted;
        // AddDomainEvent(new ClientBlacklistedEvent(Id, reason, TenantId));
        return Result.Success();
    }

    public Result SetMaxConcurrentLoans(int max)
    {
        if (max <= 0)
            return Result.Failure("Limit must be greater than zero.");

        MaxConcurrentLoans = max;
        return Result.Success();
    }
}