using System;
using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;

namespace GearTrack.Domain.Inventory.Entities;

public class Manufacturer : AggregateRoot
{
    // Właściwości z prywatnymi setterami, aby chronić stan
    public string Name { get; private set; }

    // Opcjonalne, ale bardzo przydatne dane biznesowe
    public string? CountryOfOrigin { get; private set; }
    public string? SupportWebsite { get; private set; }
    public string? SupportEmail { get; private set; }

    // 1. Pusty konstruktor wymagany przez Entity Framework Core
    private Manufacturer()
    {
    }

    // 2. Prywatny konstruktor inicjalizujący stan
    private Manufacturer(Guid id, string name, string? countryOfOrigin, string? supportWebsite, string? supportEmail)
    {
        Id = id;
        Name = name;
        CountryOfOrigin = countryOfOrigin;
        SupportWebsite = supportWebsite;
        SupportEmail = supportEmail;
    }

    // ==========================================
    // FABRYKA (Tworzenie nowego obiektu z walidacją)
    // ==========================================
    public static Result<Manufacturer> Create(string name, string? countryOfOrigin = null, string? supportWebsite = null, string? supportEmail = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Manufacturer>("Nazwa producenta jest wymagana i nie może być pusta.");

        // Jeśli masz walidację formatu email, tutaj jest idealne miejsce, aby jej użyć
        if (supportEmail is not null && !supportEmail.Contains("@"))
            return Result.Failure<Manufacturer>("Podany adres email wsparcia jest nieprawidłowy.");

        var manufacturer = new Manufacturer(Guid.NewGuid(), name, countryOfOrigin, supportWebsite, supportEmail);

        // Opcjonalnie: AddDomainEvent(new ManufacturerRegisteredEvent(manufacturer.Id, name));

        return Result.Success(manufacturer);
    }

    // ==========================================
    // LOGIKA BIZNESOWA (Zachowania)
    // ==========================================

    public Result UpdateContactInfo(string? supportWebsite, string? supportEmail)
    {
        if (supportEmail is not null && !supportEmail.Contains("@"))
            return Result.Failure("Podany adres email wsparcia jest nieprawidłowy.");

        SupportWebsite = supportWebsite;
        SupportEmail = supportEmail;

        return Result.Success();
    }

    public Result UpdateName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            return Result.Failure("Nowa nazwa producenta nie może być pusta.");

        Name = newName;

        return Result.Success();
    }
}