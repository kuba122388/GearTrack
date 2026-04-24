using GearTrack.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StockSync.Application.Common.Interfaces;

namespace GearTrack.Application.Features.Users.Queries;

public static class GetUserProfile
{
    public record UserProfileDto(
        string Email,
        string FirstName,
        string LastName,
        string? City
     );

    public record GetUserProfileQuery(string UserId) : IRequest<IQueryable<UserProfileDto>>;

    public class GetUserProfileHandler(IAppDbContext context) : IRequestHandler<GetUserProfileQuery, IQueryable<UserProfileDto>>
    {
        public Task<IQueryable<UserProfileDto>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(context.Users
                .Where(u => u.Id == request.UserId)
                .Select(u => new UserProfileDto(u.Email!, u.FirstName, u.LastName, u.City)));
        }
    }
}