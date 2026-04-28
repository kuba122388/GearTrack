using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Extensions;
using GearTrack.Domain.Inventory.Enums;
using Microsoft.EntityFrameworkCore;

namespace GearTrack.Application.Features.Inventory.Queries;

[Feature]
public static class GetEquipmentById
{
    public record Request(Guid Id);

    public record Response(
        Guid Id,
        string Name,
        string SerialNumber,
        string AssetCode,
        EquipmentStatus Status,
        Guid ManufacturerId,
        Guid CurrentWarehouseId,
        Guid? AssignedToUserId,
        bool HasValidInspection,
        InspectionDto? LatestInspection
    );

    public record InspectionDto(
        DateTime InspectionDate,
        DateTime ValidUntil,
        string InspectorName,
        bool Passed,
        string? Notes,
        string? FailedReason
    );

    public class Handler(IAppDbContextFactory factory)
    {
        public IQueryable<Response> Execute(Request request)
        {
            var context = factory.CreateDbContext();
            var now = DateTime.UtcNow; // Pobieramy czas raz przed zapytaniem

            return context.Equipment
                .AsNoTracking()
                .Where(e => e.Id == request.Id)
                .Select(e => new Response(
                    e.Id,
                    e.Name,
                    e.SerialNumber,
                    e.AssetCode.Value, // Mapowanie Value Object na string
                    e.Status,
                    e.ManufacturerId,
                    e.CurrentWarehouseId,
                    e.AssignedToUserId,

                    // Logika sprawdzania ważności przeglądu po stronie SQL
                    e.Inspections.Any(i => i.Passed && i.ValidUntil >= now),

                    // Pobranie ostatniej inspekcji (Top 1) bezpośrednio w projekcji
                    e.Inspections
                        .OrderByDescending(i => i.InspectionDate)
                        .Select(i => new InspectionDto(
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
}