using GearTrack.Api.GraphQL;
using GearTrack.Application.Features.Users.Commands;
using MediatR;
using StockSync.Application.Features.Users.Commands;

namespace GearTrack.Api.GraphQL.Users.Mutations
{
    public record CreateUserInput(
        string Email,
        string Password,
        string FirstName,
        string LastName,
        string? City
     );

    [ExtendObjectType(typeof(Mutation))] 
    public class CreateUserMutation
    {
        public async Task<CreateUserCommand.CreateUserPayload> CreateUser(
            CreateUserInput input,
            [Service] IMediator mediator)
        {
            var request = new CreateUserCommand.CreateUserRequest(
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