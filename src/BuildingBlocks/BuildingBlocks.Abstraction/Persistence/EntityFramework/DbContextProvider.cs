using BuildingBlocks.Abstraction.Persistence.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Abstraction.Persistence.EntityFramework;

public class DbContextProvider<TDbContext>(IEfUnitOfWorkProvider efUnitOfWorkProvider)
    : IDbContextProvider<TDbContext>
    where TDbContext : DbContext
{
    private readonly IEfUnitOfWorkProvider efUnitOfWorkProvider = efUnitOfWorkProvider;

    public TDbContext GetDbContext()
    {
        var unitOfWork = this.efUnitOfWorkProvider.GetUnitOfWork<TDbContext>(CancellationToken.None);
        return (TDbContext)unitOfWork.GetDbContext();
    }
}
