using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Extensions;
using Microsoft.EntityFrameworkCore;

namespace GearTrack.Application.Features.Inventory.Queries;

[Feature]
public static class GetEquipmentList
{
    // Pusty request dla spójności interfejsów CQRS
    public record Request();

    public record Response(
        Guid Id,
        string Name,
        string SerialNumber,
        string AssetCode,
        bool HasValidInspection,
        InspectionDto? LatestInspection
    );

    public record InspectionDto(
        DateTime InspectionDate,
        DateTime ValidUntil,
        bool Passed
    );

    public class Handler(IAppDbContextFactory factory)
    {
        public IQueryable<Response> Execute(Request request)
        {
            var context = factory.CreateDbContext();
            var now = DateTime.UtcNow;

            return context.Equipment
                .AsNoTracking()
                .Select(e => new Response(
                    e.Id,
                    e.Name,
                    e.SerialNumber,
                    e.AssetCode.Value,

                    // Optymalna projekcja boolean bezpośrednio w SQL
                    e.Inspections.Any(i => i.Passed && i.ValidUntil >= now),

                    // Pobieramy tylko okrojony zestaw danych dla listy
                    e.Inspections
                        .OrderByDescending(i => i.InspectionDate)
                        .Select(i => new InspectionDto(
                            i.InspectionDate,
                            i.ValidUntil,
                            i.Passed))
                        .FirstOrDefault()
                ));
        }
    }
}