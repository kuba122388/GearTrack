using GearTrack.Application.Common.Models;
using GearTrack.Application.Extensions;
using GearTrack.Domain.Common.Entities;
using Microsoft.AspNetCore.Identity;

namespace GearTrack.Application.Features.Auth.Commands;

[Feature]
public static class Register
{
    public record Request(
        string Email,
        string Password,
        string FirstName,
        string LastName
    );

    public record Response : BasePayload
    {
        public Guid? UserId { get; init; }

        public Response(Guid userId) : base(true) => UserId = userId;
        public Response(Error error) : base(false, error) { }
    }

    public class Handler(UserManager<User> userManager)
    {
        public async Task<Response> ExecuteAsync(Request request)
        {
            User newUser;

            try
            {
                // Tworzymy użytkownika podstawowym konstruktorem
                newUser = new User(request.Email, request.FirstName, request.LastName);
            }
            catch (FormatException)
            {
                return new Response(new Error("User.InvalidEmail", "Podany adres e-mail ma nieprawidłowy format."));
            }

            var result = await userManager.CreateAsync(newUser, request.Password);

            if (!result.Succeeded)
            {
                var firstError = result.Errors.First();
                return new Response(new Error(firstError.Code, firstError.Description));
            }

            return new Response(newUser.Id);
        }
    }
}