using GearTrack.Application.Common.Models;
using GearTrack.Application.Extensions;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.Enums;
using GearTrack.Domain.Common.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace GearTrack.Application.Features.Users.Commands;

[Feature]
public static class CreateUser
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
        string Email,
        string Password,
        string FirstName,
        string LastName,
        List<AddressDto>? Addresses = null,
        List<ContactDto>? Contacts = null
    );

    public record Response : BasePayload
    {
        public Guid? UserId { get; init; }

        public Response(Guid userId) : base(true) => UserId = userId;
        public Response(Error error) : base(false, error) { }
    }

    public class Handler(UserManager<User> userManager)
    {
        public async Task<Response> ExecuteAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            User newUser;

            try
            {
                newUser = new User(request.Email, request.FirstName, request.LastName);
            }
            catch (FormatException)
            {
                return new Response(new Error("User.InvalidEmail", "Podany adres e-mail ma nieprawidłowy format."));
            }

            if (request.Addresses is not null)
            {
                foreach (var addrDto in request.Addresses)
                {
                    var addressResult = Address.Create(
                        addrDto.Street, addrDto.BuildingNumber, addrDto.PostalCode,
                        addrDto.City, addrDto.Country, addrDto.ApartmentNumber);

                    if (addressResult.IsSuccess)
                    {
                        var address = addressResult.Value.WithIsPrimary(addrDto.IsPrimary);
                        newUser.AddAddress(address);
                    }
                }
            }

            if (request.Contacts is not null)
            {
                foreach (var contactDto in request.Contacts)
                {
                    var contactResult = Contact.Create(
                        contactDto.Type, contactDto.Value, contactDto.Label);

                    if (contactResult.IsSuccess)
                    {
                        var contact = contactResult.Value.WithIsPrimary(contactDto.IsPrimary);
                        newUser.AddContact(contact);
                    }
                }
            }

            var result = await userManager.CreateAsync(newUser, request.Password);

            if (!result.Succeeded)
            {
                var firstError = result.Errors.First();
                return new Response(new Error(firstError.Code, firstError.Description));
            }

            return new Response(newUser.Id);
        }
    }
}