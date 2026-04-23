// Plik: StockSync.Api/GraphQL/Users/UserQueries.cs
using GearTrack.Api.GraphQL;
using GearTrack.Application.Features.Users.Queries;
using HotChocolate.Data;
using MediatR;

namespace GearTrack.Api.GraphQL.Users.Queries;

[ExtendObjectType(typeof(Query))] // To jest klucz! Doklejamy się do pustego Query.cs
public class UserQueries
{
    [UseProjection]
    public async Task<IQueryable<GetUserProfile.UserProfileDto>> GetUser(
        string userId,
        [Service] IMediator mediator)
    {
        return await mediator.Send(new GetUserProfile.GetUserProfileQuery(userId));
    }
}