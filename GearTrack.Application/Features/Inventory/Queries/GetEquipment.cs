using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Common.Mappings; // Dodajesz using do mapowań
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GearTrack.Application.Features.Inventory.Queries;

public static class GetEquipment
{
    public record GetEquipmentQuery(Guid EquipmentId) : IRequest<EquipmentDto?>;

    public class GetEquipmentHandler(IAppDbContext context)
        : IRequestHandler<GetEquipmentQuery, EquipmentDto?>
    {
        public async Task<EquipmentDto?> Handle(
            GetEquipmentQuery request,
            CancellationToken cancellationToken)
        {
            return await context.Equipment
                .Where(e => e.Id == request.EquipmentId)
                .ProjectToDto() // <-- Używasz czystej metody rozszerzającej
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}