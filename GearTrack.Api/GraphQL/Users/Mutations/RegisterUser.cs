using GearTrack.Api.GraphQL;
using GearTrack.Application.Features.Users.Commands;
using MediatR;
using StockSync.Application.Features.Users.Commands;

namespace GearTrack.Api.GraphQL.Users.Mutations
{
    // 1. Definiujemy obiekt wejściowy specjalnie dla GraphQL.
    // Dzięki temu schemat będzie wyglądał ładnie (jeden obiekt 'input' zamiast 5 osobnych parametrów).
    public record RegisterUserInput(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string? City
     );

    // 2. Rejestrujemy klasę jako rozszerzenie głównego typu Mutation
    [ExtendObjectType(typeof(Mutation))] // <--- Używasz typu zamiast stringa
    public class RegisterUser
    {
        // 3. Właściwy resolver (endpoint) GraphQL
        public async Task<RegisterUserCommand.RegisterUserPayload> RegisterUser(
            RegisterUserInput input,
            [Service] IMediator mediator) // Wstrzykujemy MediatR za pomocą [Service]
        {
            // KROK A: Mapowanie wejścia (Input) na żądanie MediatR (Request)
            var request = new RegisterUserCommand.RegisterUserRequest(
                input.Email,
                input.Password,
                input.FirstName,
                input.LastName,
                input.City
            );

            // KROK B: Wysyłamy do warstwy Application i zwracamy wynik (Payload)
            return await mediator.Send(request);
        }
    }
}