using GearTrack.Api.GraphQL;
using GearTrack.Application.Features.Users.Commands;
using MediatR;

namespace GearTrack.Api.GraphQL.Users.Mutations
{
    public record RegisterUserInput(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string? City
     );

    [ExtendObjectType(typeof(Mutation))] 
    public class RegisterUserMutation
    {
        public async Task<RegisterUserCommand.RegisterUserPayload> RegisterUser(
            RegisterUserInput input,
            [Service] IMediator mediator) 
        {
            var request = new RegisterUserCommand.RegisterUserRequest(
                input.Email,
                input.Password,
                input.FirstName,
                input.LastName,
                input.City
            );

            return await mediator.Send(request);
        }
    }
}