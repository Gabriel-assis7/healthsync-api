using BuildingBlocks.Abstraction.Events;

namespace BuildingBlocks.Abstraction.Domain.Aggregates;

public interface IAggregateRoot
{
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}
