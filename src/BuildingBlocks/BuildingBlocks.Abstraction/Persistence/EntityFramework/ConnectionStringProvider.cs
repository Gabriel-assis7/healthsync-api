namespace BuildingBlocks.Abstraction.Persistence.EntityFramework
{
    public class ConnectionStringProvider(string connectionString) : IConnectionStringProvider
    {
        public string Value { get; } = connectionString;
    }
}
