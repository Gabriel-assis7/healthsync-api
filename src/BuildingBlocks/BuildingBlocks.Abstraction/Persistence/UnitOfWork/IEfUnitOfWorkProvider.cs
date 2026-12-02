using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Abstraction.Persistence.UnitOfWork;

public interface IEfUnitOfWorkProvider
{
    EfUnitOfWork GetUnitOfWork<TDbContext>(CancellationToken cancellationToken)
        where TDbContext : DbContext;

    Task RemoveUnitOfWorksAsync();
}
