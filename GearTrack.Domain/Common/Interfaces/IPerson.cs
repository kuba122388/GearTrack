namespace GearTrack.Domain.Common.Interfaces;

public interface IPerson : IHasContacts
{
    string FirstName { get; }
    string LastName { get; }
    string FullName => $"{FirstName} {LastName}";
}