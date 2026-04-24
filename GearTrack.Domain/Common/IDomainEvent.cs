using System;

namespace GearTrack.Domain.Common;

// 1. Rozbudowany interfejs
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
}

// 2. Klasa bazowa (rekord), która załatwia powtarzalny kod za nas
// Używamy 'record', aby zagwarantować niezmienność (immutability)
public abstract record BaseDomainEvent : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}