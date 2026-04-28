// GearTrack.Domain/Parties/Company.cs
using CSharpFunctionalExtensions;
using GearTrack.Domain.Common;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.Interfaces;
using GearTrack.Domain.Common.ValueObjectCollections;
using GearTrack.Domain.Common.ValueObjects;
using GearTrack.Domain.Parties.Enums;

namespace GearTrack.Domain.Parties;

public class Company : AggregateRoot, IHasAddresses, IHasContacts, ITenantEntity
{
    // ── Tożsamość firmy ────────────────────────────────────────
    public string LegalName { get; private set; }          // oficjalna nazwa prawna
    public string? TradeName { get; private set; }         // nazwa handlowa (opcjonalna)
    public string TaxId { get; private set; }              // NIP
    public string? RegNumber { get; private set; }         // KRS / REGON
    public CompanyStatus Status { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public Guid TenantId { get; private set; }

    // ── IHasAddresses / IHasContacts ──────────────────────────
    public AddressCollection Addresses { get; private set; } = new();
    public ContactCollection Contacts { get; private set; } = new();

    // ── Osoby kontaktowe po stronie firmy ─────────────────────
    private readonly List<ContactPerson> _contactPersons = [];
    public IReadOnlyCollection<ContactPerson> ContactPersons => _contactPersons.AsReadOnly();

    public ContactPerson? PrimaryContactPerson =>
        _contactPersons.FirstOrDefault(p => p.IsPrimary);

    // ── Rola: Klient B2B ──────────────────────────────────────
    public int MaxConcurrentLoans { get; private set; } = 10;
    public int ActiveLoanCount { get; private set; }

    private readonly List<Guid> _loanIds = [];
    public IReadOnlyCollection<Guid> LoanIds => _loanIds.AsReadOnly();

    private readonly List<Guid> _reservationIds = [];
    public IReadOnlyCollection<Guid> ReservationIds => _reservationIds.AsReadOnly();

    // ── Rola: Pracodawca ──────────────────────────────────────
    private readonly List<Guid> _employeeIds = [];
    public IReadOnlyCollection<Guid> EmployeeIds => _employeeIds.AsReadOnly();

    protected Company() { }

    private Company(Guid id, string legalName, string taxId, string? tradeName, string? regNumber)
    {
        Id = id;
        LegalName = legalName;
        TaxId = taxId;
        TradeName = tradeName;
        RegNumber = regNumber;
        Status = CompanyStatus.Active;
        RegisteredAt = DateTime.UtcNow;
    }

    // ── Factory ────────────────────────────────────────────────
    public static Result<Company> Create(
        string legalName,
        string taxId,
        string? tradeName = null,
        string? regNumber = null)
    {
        if (string.IsNullOrWhiteSpace(legalName))
            return Result.Failure<Company>("Legal name is required.");

        if (string.IsNullOrWhiteSpace(taxId))
            return Result.Failure<Company>("Tax ID (NIP) is required.");

        var company = new Company(Guid.NewGuid(), legalName, taxId, tradeName, regNumber);
        // AddDomainEvent(new CompanyRegisteredEvent(company.Id, legalName, taxId, company.TenantId));
        return Result.Success(company);
    }

    // ── Delegacja adresów i kontaktów ─────────────────────────
    public Result AddAddress(Address address) => Addresses.Add(address);
    public Result RemoveAddress(Address address) => Addresses.Remove(address);
    public Result SetPrimaryAddress(Address address) => Addresses.SetPrimary(address);
    public Result ReplaceAddress(Address old, Address @new) => Addresses.Replace(old, @new);

    public Result AddContact(Contact contact) => Contacts.Add(contact);
    public Result RemoveContact(Contact contact) => Contacts.Remove(contact);
    public Result SetPrimaryContact(Contact contact) => Contacts.SetPrimary(contact);
    public Result ReplaceContact(Contact old, Contact @new) => Contacts.Replace(old, @new);

    // ── Osoby kontaktowe ──────────────────────────────────────
    public Result AddContactPerson(ContactPerson person)
    {
        if (_contactPersons.Any(p => p.Email == person.Email))
            return Result.Failure("A contact person with this email already exists.");

        if (!_contactPersons.Any() || person.IsPrimary)
            DemotePrimaryContactPersons();

        var toAdd = !_contactPersons.Any()
            ? person.WithIsPrimary(true)
            : person;

        _contactPersons.Add(toAdd);
        return Result.Success();
    }

    public Result RemoveContactPerson(Guid contactPersonId)
    {
        var person = _contactPersons.FirstOrDefault(p => p.Id == contactPersonId);
        if (person is null)
            return Result.Failure("Contact person not found.");

        _contactPersons.Remove(person);

        if (person.IsPrimary && _contactPersons.Any())
            _contactPersons[0] = _contactPersons[0].WithIsPrimary(true);

        return Result.Success();
    }

    public Result SetPrimaryContactPerson(Guid contactPersonId)
    {
        var person = _contactPersons.FirstOrDefault(p => p.Id == contactPersonId);
        if (person is null)
            return Result.Failure("Contact person not found.");

        DemotePrimaryContactPersons();
        var index = _contactPersons.IndexOf(person);
        _contactPersons[index] = person.WithIsPrimary(true);

        return Result.Success();
    }

    private void DemotePrimaryContactPersons()
    {
        var updated = _contactPersons.Select(p => p.WithIsPrimary(false)).ToList();
        _contactPersons.Clear();
        _contactPersons.AddRange(updated);
    }

    // ── Rola: Klient B2B ──────────────────────────────────────
    public Result CanBorrow()
    {
        if (Status == CompanyStatus.Suspended)
            return Result.Failure($"Company '{LegalName}' is suspended.");

        if (Status == CompanyStatus.Blacklisted)
            return Result.Failure($"Company '{LegalName}' is blacklisted.");

        if (ActiveLoanCount >= MaxConcurrentLoans)
            return Result.Failure(
                $"Company '{LegalName}' has reached the limit of {MaxConcurrentLoans} concurrent loans.");

        return Result.Success();
    }

    public Result RegisterLoan(Guid loanId)
    {
        var canBorrow = CanBorrow();
        if (canBorrow.IsFailure) return canBorrow;

        _loanIds.Add(loanId);
        ActiveLoanCount++;
        return Result.Success();
    }

    public Result RegisterReturn(Guid loanId)
    {
        if (!_loanIds.Contains(loanId))
            return Result.Failure("Loan not associated with this company.");

        if (ActiveLoanCount > 0) ActiveLoanCount--;
        return Result.Success();
    }

    public Result RegisterReservation(Guid reservationId)
    {
        _reservationIds.Add(reservationId);
        return Result.Success();
    }

    // ── Rola: Pracodawca ──────────────────────────────────────
    public Result AddEmployee(Guid employeeId)
    {
        if (_employeeIds.Contains(employeeId))
            return Result.Failure("Employee is already associated with this company.");

        _employeeIds.Add(employeeId);
        return Result.Success();
    }

    public Result RemoveEmployee(Guid employeeId)
    {
        if (!_employeeIds.Contains(employeeId))
            return Result.Failure("Employee not found in this company.");

        _employeeIds.Remove(employeeId);
        return Result.Success();
    }

    // ── Zarządzanie statusem ───────────────────────────────────
    public Result UpdateDetails(string legalName, string? tradeName)
    {
        if (string.IsNullOrWhiteSpace(legalName))
            return Result.Failure("Legal name cannot be empty.");

        LegalName = legalName;
        TradeName = tradeName;
        return Result.Success();
    }

    public Result Suspend(string reason)
    {
        if (Status == CompanyStatus.Blacklisted)
            return Result.Failure("Cannot suspend a blacklisted company.");

        Status = CompanyStatus.Suspended;
        // AddDomainEvent(new CompanySuspendedEvent(Id, reason, TenantId));
        return Result.Success();
    }

    public Result Reinstate()
    {
        if (Status != CompanyStatus.Suspended)
            return Result.Failure("Only suspended companies can be reinstated.");

        Status = CompanyStatus.Active;
        return Result.Success();
    }

    public Result Blacklist(string reason)
    {
        if (ActiveLoanCount > 0)
            return Result.Failure("Cannot blacklist a company with active loans.");

        Status = CompanyStatus.Blacklisted;
        // AddDomainEvent(new CompanyBlacklistedEvent(Id, reason, TenantId));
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