using GearTrack.Application.Features.Auth.Commands;
using GearTrack.Application.Features.Users.Commands;
using MediatR;

namespace GearTrack.Api.GraphQL.Users;

[ExtendObjectType(typeof(Mutation))]
public class LoginUserMutation
{
    public record LoginInput(
        string Email,
        string Password
    );

    public async Task<LoginUserCommand.LoginPayload> Login(
        LoginInput input,
        [Service] IMediator mediator,
        CancellationToken cancellationToken)
    {
        var request = new LoginUserCommand.LoginUserRequest(input.Email, input.Password);

        return await mediator.Send(request, cancellationToken);
    }
}