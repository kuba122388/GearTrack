using CSharpFunctionalExtensions;
using System.Collections.Generic;

namespace GearTrack.Domain.Common.ValueObjects;

public class Address : ValueObject
{
    public string Street { get; }
    public string BuildingNumber { get; }
    public string? ApartmentNumber { get; } // Nullable, bo nie każdy adres ma numer lokalu
    public string PostalCode { get; }
    public string City { get; }
    public string Country { get; }
    public bool IsPrimary { get; init; }

    private Address() { }

    // Prywatny konstruktor dbający o niezmienność
    private Address(string street, string buildingNumber, string? apartmentNumber, string postalCode, string city, string country)
    {
        Street = street;
        BuildingNumber = buildingNumber;
        ApartmentNumber = apartmentNumber;
        PostalCode = postalCode;
        City = city;
        Country = country;
    }

    // Fabryka z walidacją najważniejszych pól
    public static Result<Address> Create(string street, string buildingNumber, string postalCode, string city, string country = "Polska", string? apartmentNumber = null)
    {
        return Result.Success(new Address(street, buildingNumber, apartmentNumber, postalCode, city, country));
    }

    // Dodaj do Address
    public Address WithIsPrimary(bool isPrimary)
    {
        return new Address(Street, BuildingNumber, ApartmentNumber, PostalCode, City, Country)
        {
            IsPrimary = isPrimary
        };
    }

    // Metoda wymagana przez bibliotekę do porównywania obiektów
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Street.ToLowerInvariant(); // Ignorujemy wielkość liter przy porównywaniu
        yield return BuildingNumber;
        yield return ApartmentNumber ?? string.Empty; // Zabezpieczenie przed nullem
        yield return PostalCode;
        yield return City.ToLowerInvariant();
        yield return Country.ToLowerInvariant();
    }
}