using GearTrack.Application.Features.Users.Commands;

namespace GearTrack.Api.GraphQL.Users.Mutations;

[ExtendObjectType(typeof(Mutation))]
public class UserMutations
{
    public async Task<CreateUser.Response> CreateUser(
        CreateUser.Request request,
        [Service] CreateUser.Handler handler,
        CancellationToken cancellationToken)
    {
        return await handler.ExecuteAsync(request, cancellationToken);
    }

    public async Task<UpdateUser.Response> UpdateUserProfile(
        UpdateUser.Request request,
        [Service] UpdateUser.Handler handler,
        CancellationToken cancellationToken)
    {
        return await handler.ExecuteAsync(request, cancellationToken);
    }
}