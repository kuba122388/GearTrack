// GearTrack.Domain.Loans/Enums/ClientStatus.cs
namespace GearTrack.Domain.Staff.Enums;

public enum ClientStatus
{
    Active,
    Suspended,    // tymczasowa blokada, można przywrócić
    Blacklisted   // trwała blokada
}