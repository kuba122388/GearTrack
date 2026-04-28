using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.ValueObjectCollections;
using GearTrack.Domain.Common.ValueObjects;

namespace GearTrack.Domain.Common.Interfaces;

public interface IHasAddresses
{
    AddressCollection Addresses { get; }

    Result AddAddress(Address address) => Addresses.Add(address);
    Result RemoveAddress(Address address) => Addresses.Remove(address);
    Result SetPrimaryAddress(Address address) => Addresses.SetPrimary(address);
    Result ReplaceAddress(Address old, Address @new) => Addresses.Replace(old, @new);
}