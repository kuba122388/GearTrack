using GearTrack.Domain.Inventory.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GearTrack.Application.Features.Inventory;

public record EquipmentDto(
    Guid Id,
    string Name,
    string SerialNumber,
    string AssetCode,
    EquipmentStatus Status,
    Guid ManufacturerId,
    Guid CurrentWarehouseId,
    Guid? AssignedToUserId,
    bool HasValidInspection,
    TechnicalInspectionDto? LatestInspection
);

public record TechnicalInspectionDto(
    DateTime InspectionDate,
    DateTime ValidUntil,
    string InspectorName,
    bool Passed,
    string? Notes,
    string? FailedReason
);