using GearTrack.Application.Common.Models;
using GearTrack.Application.Extensions;
using GearTrack.Domain.Common.Entities;
using Microsoft.AspNetCore.Identity;
using StockSync.Application.Common.Interfaces;
using System.Diagnostics.CodeAnalysis;

namespace GearTrack.Application.Features.Auth.Commands;

[Feature]
public static class Login
{
    public record Request(string Email, string Password);

    public record Response : BasePayload
    {
        public string? Token { get; init; }

        public Response(string token) : base(true) => Token = token;
        public Response(Error error) : base(false, error) { }
    }

    public class Handler(
        UserManager<User> userManager,
        IJwtProvider jwtProvider)
    {
        public async Task<Response> ExecuteAsync(Request request)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user is null)
            {
                return new Response(new Error("Auth.InvalidCredentials", "Nieprawidłowy email lub hasło."));
            }

            var isPasswordValid = await userManager.CheckPasswordAsync(user, request.Password);
            if (!isPasswordValid)
            {
                return new Response(new Error("Auth.InvalidCredentials", "Nieprawidłowy email lub hasło."));
            }

            var token = jwtProvider.GenerateToken(user);

            return new Response(token);
        }
    }
}