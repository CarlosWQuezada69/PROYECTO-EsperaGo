using System;

namespace EsperaGo.BuildingBlocks.Domain;

/// <summary>
/// Base class for all aggregate roots in the system.
/// </summary>
public abstract class AggregateRoot<TId> where TId : notnull
{
    public TId Id { get; protected set; } = default!;

    private readonly List<DomainEvent?> _domainEvents = new();

    public IReadOnlyCollection<DomainEvent?> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(DomainEvent? domainEvent)
    {
        if (domainEvent is not null)
        {
            _domainEvents.Add(domainEvent);
        }
    }

    protected void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}

/// <summary>
/// Base class for all domain events.
/// </summary>
public abstract record DomainEvent(
    DateTime OccurredOn,
    Guid AggregateId);
