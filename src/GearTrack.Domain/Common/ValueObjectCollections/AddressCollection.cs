using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.ValueObjects;

namespace GearTrack.Domain.Common.ValueObjectCollections;

public sealed class AddressCollection
{
    private readonly List<Address> _addresses = [];
    public IReadOnlyCollection<Address> Addresses => _addresses.AsReadOnly();
    public Address? PrimaryAddress => _addresses.FirstOrDefault(a => a.IsPrimary);
    public bool HasAny => _addresses.Any();
    public AddressCollection() { }

    public Result Add(Address address)
    {
        if (_addresses.Any(a => a == address))
            return Result.Failure("This address already exists.");

        if (!_addresses.Any() || address.IsPrimary)
            DemoteAllToNonPrimary();

        // First address always becomes primary
        var toAdd = !_addresses.Any()
            ? address.WithIsPrimary(true)
            : address;

        _addresses.Add(toAdd);
        return Result.Success();
    }

    public Result Remove(Address address)
    {
        if (!_addresses.Contains(address))
            return Result.Failure("Address not found.");

        _addresses.Remove(address);

        if (address.IsPrimary && _addresses.Any())
            _addresses[0] = _addresses[0].WithIsPrimary(true);

        return Result.Success();
    }

    public Result SetPrimary(Address address)
    {
        if (!_addresses.Contains(address))
            return Result.Failure("Address not found.");

        var updated = _addresses
            .Select(a => a.WithIsPrimary(a == address))
            .ToList();

        _addresses.Clear();
        _addresses.AddRange(updated);
        return Result.Success();
    }

    public Result Replace(Address oldAddress, Address newAddress)
    {
        var index = _addresses.IndexOf(oldAddress);
        if (index == -1)
            return Result.Failure("Address to replace not found.");

        _addresses[index] = newAddress.WithIsPrimary(oldAddress.IsPrimary);
        return Result.Success();
    }

    private void DemoteAllToNonPrimary()
    {
        var demoted = _addresses
            .Select(a => a.WithIsPrimary(false))
            .ToList();

        _addresses.Clear();
        _addresses.AddRange(demoted);
    }
}