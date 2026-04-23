using GearTrack.Application.Common.Models;
using GearTrack.Domain.Entities;
using GearTrack.Domain.Entities.Common;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GearTrack.Application.Features.Users.Commands;

public static class CreateUserCommand
{
    // 1. DTO wejściowe - to, co frontend wysyła do serwera
    public record CreateUserRequest(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string? City) : IRequest<CreateUserPayload>;
   
    public record CreateUserPayload : BasePayload
    {
        public string? UserId { get; init; }

        public CreateUserPayload(string userId) : base(true)
        {
            UserId = userId;
        }

        // Konstruktor na BŁĄD
        public CreateUserPayload(Error error) : base(false, error)
        {
        }
    }

    // 3. Handler - serce operacji
    public class RegisterUserHandler(UserManager<User> userManager) : IRequestHandler<CreateUserRequest, CreateUserPayload>
    {
        public async Task<CreateUserPayload> Handle(CreateUserRequest request, CancellationToken cancellationToken)
        {
            User newUser;

            // KROK 1: Próba stworzenia użytkownika za pomocą Twojego bezpiecznego konstruktora
            try
            {
                newUser = new User(request.Email, request.FirstName, request.LastName, request.City);
            }
            catch (FormatException)
            {
                // Jeśli MailAddress wyrzuci błąd, łapiemy go i zwracamy piękny obiekt Error
                return new CreateUserPayload(new Error("User.InvalidEmail", "Podany adres e-mail ma nieprawidłowy format."));
            }

            // KROK 2: Zapis do bazy danych z automatycznym hashowaniem hasła przez Identity
            var result = await userManager.CreateAsync(newUser, request.Password);

            // KROK 3: Sprawdzamy, czy Identity nie ma obiekcji (np. email już istnieje w bazie, hasło nie ma znaku specjalnego)
            if (!result.Succeeded)
            {
                // Bierzemy pierwszy błąd z listy Identity i mapujemy go na nasz własny obiekt Error
                var firstError = result.Errors.First();
                return new CreateUserPayload(new Error(firstError.Code, firstError.Description));
            }

            // KROK 4: Pełen sukces! Zwracamy wygenerowane ID użytkownika.
            return new CreateUserPayload(newUser.Id);
        }
    }
}