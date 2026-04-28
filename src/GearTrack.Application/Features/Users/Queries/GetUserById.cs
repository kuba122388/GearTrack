using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Extensions;
using Microsoft.EntityFrameworkCore;

namespace GearTrack.Application.Features.Users.Queries;

[Feature]
public static class GetUserById
{
    public record Request(Guid UserId);

    public record AddressDto(
        string Street,
        string BuildingNumber,
        string? ApartmentNumber,
        string PostalCode,
        string City,
        string Country,
        bool IsPrimary
    );

    public record ContactDto(
        string Type,
        string Value,
        string? Label,
        bool IsPrimary
    );

    public record Response(
        Guid UserId,
        string Email,
        string FirstName,
        string LastName,
        DateTime CreatedAt,
        bool IsEmailConfirmed,
        bool IsActive,
        string? PhoneNumber,
        Guid TenantId,
        IEnumerable<AddressDto> Addresses,
        IEnumerable<ContactDto> Contacts
    );

    public class Handler(IAppDbContextFactory factory)
    {
        public IQueryable<Response> Execute(Request request)
        {
            var context = factory.CreateDbContext();

            return context.Users
                .AsNoTracking()
                .Where(u => u.Id == request.UserId)
                .Select(u => new Response(
                    u.Id,
                    u.Email ?? string.Empty,
                    u.FirstName,
                    u.LastName,
                    u.CreatedAt,
                    u.IsEmailConfirmed,
                    u.IsActive,
                    u.PhoneNumber,
                    u.TenantId,

                    u.Addresses.Addresses.Select(a => new AddressDto(
                        a.Street,
                        a.BuildingNumber,
                        a.ApartmentNumber,
                        a.PostalCode,
                        a.City,
                        a.Country,
                        a.IsPrimary
                    )),

                    u.Contacts.Contacts.Select(c => new ContactDto(
                        c.Type.ToString(),
                        c.Value,
                        c.Label,
                        c.IsPrimary
                    ))
                ));
        }
    }
}