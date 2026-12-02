namespace BuildingBlocks.Abstraction.Events;

public interface IEvent
{
    int EventVersion { get; }
    DateTimeOffset OccurredOn { get; }
}
