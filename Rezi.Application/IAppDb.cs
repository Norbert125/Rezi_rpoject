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
    DbSet<Specialty> Specialties { get; }
    DbSet<Seat> Seats { get; }
    DbSet<SavedScore> SavedScores { get; }
    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
