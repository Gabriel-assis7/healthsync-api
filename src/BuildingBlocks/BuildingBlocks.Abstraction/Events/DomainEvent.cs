namespace BuildingBlocks.Abstraction.Events;

public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent(int eventVersion = 1, DateTimeOffset? occurredOn = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(eventVersion);

        EventVersion = eventVersion;
        OccurredOn = occurredOn ?? DateTimeOffset.UtcNow;
    }

    public int EventVersion { get; }
    public DateTimeOffset OccurredOn { get; }
}
