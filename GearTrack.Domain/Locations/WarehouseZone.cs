using CSharpFunctionalExtensions;
using GearTrack.Domain.Common.Entities;

namespace GearTrack.Domain.Locations;

public class WarehouseZone : BaseEntity
{
    public string Name { get; private set; }

    private WarehouseZone() { }

    internal WarehouseZone(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }
}