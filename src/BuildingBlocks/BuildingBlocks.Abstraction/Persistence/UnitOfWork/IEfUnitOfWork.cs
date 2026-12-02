using BuildingBlocks.Abstraction.Persistence.EntityFramework;

namespace BuildingBlocks.Abstraction.Persistence.UnitOfWork;

public interface IEfUnitOfWork : IUnitOfWork
{
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
