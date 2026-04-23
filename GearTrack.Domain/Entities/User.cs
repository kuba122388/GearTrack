using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net.Mail;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace GearTrack.Domain.Entities
{
    public class User : IdentityUser
    {
        // Dodatkowe pola, których nie ma w standardzie
        public override string? Email { get; set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string? City { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public bool IsEmailConfirmed { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsDeleted { get; private set; }


        protected User() { }

        public User(string email, string firstName, string lastName, string? city = null, bool isActive = true)
        {
            new MailAddress(email);

            Email = email;
            UserName = email; // Identity wymaga unikalnego UserName, więc używamy emaila
            FirstName = firstName;
            LastName = lastName;
            City = city;
            IsActive = isActive;
            CreatedAt = DateTime.UtcNow;
        }


        public void UpdateProfile(string firstName, string lastName, string? city)
        {
            // Agregat sam pilnuje swoich reguł!
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("Nie można zmienić imienia na puste.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Nie można zmienić nazwiska na puste.");

            if (!IsActive)
                throw new InvalidOperationException("Nie można edytować profilu zablokowanego użytkownika.");

            FirstName = firstName;
            LastName = lastName;
            City = city;
        }

        public void DeactivateAccount()
        {
            if (!IsActive) return; // Jeśli już jest nieaktywny, nic nie robimy

            IsActive = false;
            // Tutaj w przyszłości mógłbyś np. dodać zdarzenie domenowe (Domain Event)
            // _domainEvents.Add(new UserDeactivatedEvent(this.Id));
        }
    }
}
