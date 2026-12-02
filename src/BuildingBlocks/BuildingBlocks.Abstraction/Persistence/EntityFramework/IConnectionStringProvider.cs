namespace BuildingBlocks.Abstraction.Persistence.EntityFramework;

public interface IConnectionStringProvider
{
    string Value { get; }
}
