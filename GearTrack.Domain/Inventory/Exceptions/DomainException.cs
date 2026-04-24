using System;

namespace GearTrack.Domain.Inventory.Exceptions;

// Słowo kluczowe "abstract" - nie chcemy nigdy rzucać "pustego" DomainException
public abstract class DomainException : Exception
{
    // Unikalny kod błędu, który będzie czytelny dla Frontendu
    public string Code { get; }

    protected DomainException(string code, string message) : base(message)
    {
        Code = code;
    }
}