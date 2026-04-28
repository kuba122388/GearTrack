using GearTrack.Application.Features.Auth.Commands;

namespace GearTrack.Api.GraphQL.Auth.Mutations;

[ExtendObjectType(typeof(Mutation))]
public class AuthMutations
{
    public async Task<Login.Response> Login(
        Login.Request input,
        [Service] Login.Handler handler)
    {
        // HotChocolate automatycznie mapuje input na Login.Request
        return await handler.ExecuteAsync(input);
    }

    public async Task<Register.Response> RegisterUser(
        Register.Request input,
        [Service] Register.Handler handler,
        CancellationToken cancellationToken)
    {
        return await handler.ExecuteAsync(input);
    }
}