using GearTrack.Application.Features.Users.Queries;
using Microsoft.EntityFrameworkCore;

namespace GearTrack.Api.GraphQL.Users.Queries;

[ExtendObjectType(typeof(Query))]
public class UserQueries
{
    [UsePaging(DefaultPageSize =10,MaxPageSize = 50)]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public IQueryable<GetAllUsers.Response> GetAllUsers(
        [Service] GetAllUsers.Handler handler)
    {
        // Przekazujemy pusty Request zgodnie ze zrefaktoryzowanym wzorcem
        return handler.Execute(new GetAllUsers.Request());
    }

    [UseProjection]
    public async Task<GetUserById.Response?> GetUserById(
        GetUserById.Request input,
        [Service] GetUserById.Handler handler,
        CancellationToken cancellationToken)
    {
        return await handler.Execute(input)
            .FirstOrDefaultAsync(cancellationToken);
    }
}