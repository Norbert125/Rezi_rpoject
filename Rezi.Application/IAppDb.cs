using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Rezi.Domain;

namespace Rezi.Application;

// What the use cases need from the database. AppDbContext (Infrastructure) implements it,
// so Application never depends on PostgreSQL directly.
public interface IAppDb
{
    DbSet<County> Counties { get; }
    DbSet<Result> Results { get; }
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
