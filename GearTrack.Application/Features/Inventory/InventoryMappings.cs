using GearTrack.Domain.Inventory;
using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Application.Features.Inventory;

public static class InventoryMappings
{
    public static IQueryable<EquipmentDto> ProjectToDto(this IQueryable<Equipment> query)
    {
        return query.Select(e => new EquipmentDto(
            e.Id,
            e.Name,
            e.SerialNumber,
            e.AssetCode.Value,
            e.Status,
            e.ManufacturerId,
            e.CurrentWarehouseId,
            e.AssignedToUserId,
            e.Inspections.Any(i => i.Passed && i.ValidUntil >= DateTime.UtcNow),
            e.Inspections
                .OrderByDescending(i => i.InspectionDate)
                .Select(i => new TechnicalInspectionDto(
                    i.InspectionDate,
                    i.ValidUntil,
                    i.InspectorName,
                    i.Passed,
                    i.Notes,
                    i.FailedReason))
                .FirstOrDefault()
        ));
    }
}
