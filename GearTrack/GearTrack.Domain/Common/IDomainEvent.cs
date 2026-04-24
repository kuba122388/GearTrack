using GearTrack.Domain.Common.Interfaces;
using MediatR;
using System;

namespace GearTrack.Domain.Common;

// 1. Rozbudowany interfejs
public interface IDomainEvent :INotification,ITenantEntity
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
    public Guid TenantId { get; init; }

    protected BaseDomainEvent(Guid tenantId)
    {
        TenantId = tenantId;
    }
}