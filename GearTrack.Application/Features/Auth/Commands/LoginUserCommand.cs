using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Common.Models;
using GearTrack.Domain.Entities;
using GearTrack.Domain.Entities.Common;
using MediatR;
using Microsoft.AspNetCore.Identity;
using StockSync.Application.Common.Interfaces;

namespace GearTrack.Application.Features.Auth.Commands;

public static class LoginUserCommand
{
    // 1. To, co przyjdzie z frontendu
    public record LoginUserRequest(string Email, string Password) : IRequest<LoginPayload>;

    // 2. Odpowiedź - zamiast UserId, zwracamy Token
    public record LoginPayload : BasePayload
    {
        public string? Token { get; init; }

        public LoginPayload(string token) : base(true) => Token = token;
        public LoginPayload(Error error) : base(false, error) { }
    }

    // 3. Handler
    public class LoginUserHandler(
        UserManager<User> userManager,
        IJwtProvider jwtProvider) : IRequestHandler<LoginUserRequest, LoginPayload>
    {
        public async Task<LoginPayload> Handle(LoginUserRequest request, CancellationToken cancellationToken)
        {
            // 1. Szukamy użytkownika po emailu
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user is null)
            {
                // Ze względów bezpieczeństwa nie mówimy, czy zły jest email, czy hasło
                return new LoginPayload(new Error("AUTH_INVALID_CREDENTIALS", "Incorrect email or password."));
            }

            // 2. Sprawdzamy hasło
            var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);
            if (!isPasswordValid)
            {
                return new LoginPayload(new Error("AUTH_INVALID_CREDENTIALS", "Incorrect email or password."));
            }

            // 3. Sukces! Generujemy token
            var token = jwtProvider.GenerateToken(user);

            return new LoginPayload(token);
        }
    }
}