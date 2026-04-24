using GearTrack.Application.Common.Interfaces;
using MediatR;
using StockSync.Application.Common.Interfaces;

namespace StockSync.Application.Features.Users.Commands
{
    public static class UpdateUserProfileCommand
    {
        // 1. Definicja danych wejściowych od użytkownika
        public record UpdateUserProfileRequest(
            string UserId,
            string FirstName,
            string LastName,
            string City) : IRequest<bool>;

        // 2. Handler, który wykonuje właściwą logikę zapisu do bazy
        public class UpdateUserProfileHandler(IAppDbContext context) : IRequestHandler<UpdateUserProfileRequest, bool>
        {
            public async Task<bool> Handle(UpdateUserProfileRequest request, CancellationToken cancellationToken)
            {
                var user = await context.Users.FindAsync([request.UserId], cancellationToken);
                if (user == null) return false;



                // Aktualizujemy dane

                // Zapisujemy zmiany w bazie
                await context.SaveChangesAsync(cancellationToken);

                return true;
            }
        }

    }
}
