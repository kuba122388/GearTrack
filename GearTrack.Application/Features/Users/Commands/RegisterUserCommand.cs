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

public static class RegisterUserCommand
{
    // 1. DTO wejściowe - to, co frontend wysyła do serwera
    public record RegisterUserRequest(
        string Email,
        string Password, // Hasło przesyłane w czystym tekście, zahashujemy je za chwilę
        string FirstName,
        string LastName,
        string? City) : IRequest<RegisterUserPayload>;

    // 2. Payload - standaryzowana odpowiedź (Sukces lub Błąd)
    public record RegisterUserPayload : BasePayload
    {
        public string? UserId { get; init; }

        // Konstruktor na SUKCES
        public RegisterUserPayload(string userId) : base(true)
        {
            UserId = userId;
        }

        // Konstruktor na BŁĄD
        public RegisterUserPayload(Error error) : base(false, error)
        {
        }
    }

    // 3. Handler - serce operacji
    public class RegisterUserHandler(UserManager<User> userManager) : IRequestHandler<RegisterUserRequest, RegisterUserPayload>
    {
        public async Task<RegisterUserPayload> Handle(RegisterUserRequest request, CancellationToken cancellationToken)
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
                return new RegisterUserPayload(new Error("User.InvalidEmail", "Podany adres e-mail ma nieprawidłowy format."));
            }

            // KROK 2: Zapis do bazy danych z automatycznym hashowaniem hasła przez Identity
            var result = await userManager.CreateAsync(newUser, request.Password);

            // KROK 3: Sprawdzamy, czy Identity nie ma obiekcji (np. email już istnieje w bazie, hasło nie ma znaku specjalnego)
            if (!result.Succeeded)
            {
                // Bierzemy pierwszy błąd z listy Identity i mapujemy go na nasz własny obiekt Error
                var firstError = result.Errors.First();
                return new RegisterUserPayload(new Error(firstError.Code, firstError.Description));
            }

            // KROK 4: Pełen sukces! Zwracamy wygenerowane ID użytkownika.
            return new RegisterUserPayload(newUser.Id);
        }
    }
}