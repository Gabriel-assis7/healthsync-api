namespace BuildingBlocks.Abstraction.CustomExceptions.Domain;

public class EntityNotFoundException(
    Type entityType,
    object? entityId,
    string? message = null,
    System.Exception? innerException = null)
    : DomainException(
        message ?? $"{entityType.Name} with ID '{entityId}' was not found.",
        "ENTITY_NOT_FOUND",
        404,
        innerException)
{
    public Type EntityType { get; } = entityType;

    public object? EntityId { get; } = entityId;
}
