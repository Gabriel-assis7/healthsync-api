using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Abstraction.Persistence.EntityFramework;

public interface IDbContextProvider<TDbContext>
    where TDbContext : DbContext
{
    TDbContext GetDbContext();
}
