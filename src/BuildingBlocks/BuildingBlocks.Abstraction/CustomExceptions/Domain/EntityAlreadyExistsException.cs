namespace BuildingBlocks.Abstraction.CustomExceptions.Domain;

public class EntityAlreadyExistsException(
    Type entityType,
    object? entityId,
    string message,
    System.Exception? innerException = null)
    : DomainException(message, "ENTITY_ALREADY_EXISTS", 409, innerException)
{
    public Type EntityType { get; } = entityType;

    public object? EntityId { get; } = entityId;
}
