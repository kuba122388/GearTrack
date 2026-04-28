using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Common.Models;
using GearTrack.Application.Extensions;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.Enums;
using GearTrack.Domain.Common.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace GearTrack.Application.Features.Users.Commands;

[Feature]
public static class UpdateUser
{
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
        ContactType Type,
        string Value,
        string? Label,
        bool IsPrimary
    );

    public record Request(
        Guid UserId,
        string FirstName,
        string LastName,
        List<AddressDto>? Addresses = null,
        List<ContactDto>? Contacts = null
    );

    public record Response : BasePayload
    {
        public Response() : base(true) { }
        public Response(Error error) : base(false, error) { }
    }

    public class Handler(IAppDbContext context)
    {
        public async Task<Response> ExecuteAsync(Request request, CancellationToken ct = default)
        {
            var user = await context.Users
                .Include(u => u.Addresses)
                .Include(u => u.Contacts)
                .FirstOrDefaultAsync(u => u.Id == request.UserId, ct);

            if (user == null)
            {
                return new Response(new Error("User.NotFound", "Nie odnaleziono profilu użytkownika."));
            }

            user.UpdateProfile(request.FirstName, request.LastName, null);

            if (request.Addresses != null)
            {
                foreach (var address in user.Addresses.Addresses.ToList())
                {
                    user.RemoveAddress(address);
                }

                foreach (var addrDto in request.Addresses)
                {
                    var addressResult = Address.Create(
                        addrDto.Street, addrDto.BuildingNumber, addrDto.PostalCode,
                        addrDto.City, addrDto.Country, addrDto.ApartmentNumber);

                    if (addressResult.IsSuccess)
                    {
                        var address = addressResult.Value.WithIsPrimary(addrDto.IsPrimary);
                        user.AddAddress(address);
                    }
                }
            }

            if (request.Contacts != null)
            {
                foreach (var contact in user.Contacts.Contacts.ToList())
                {
                    user.RemoveContact(contact);
                }

                foreach (var contactDto in request.Contacts)
                {
                    var contactResult = Contact.Create(contactDto.Type, contactDto.Value, contactDto.Label);

                    if (contactResult.IsSuccess)
                    {
                        var contact = contactResult.Value.WithIsPrimary(contactDto.IsPrimary);
                        user.AddContact(contact);
                    }
                }
            }

            await context.SaveChangesAsync(ct);

            return new Response();
        }
    }
}