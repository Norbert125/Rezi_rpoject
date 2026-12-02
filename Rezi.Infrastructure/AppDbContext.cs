using Microsoft.EntityFrameworkCore;

namespace Rezi.Infrastructure;

// The EF Core database context. Tables are added in slice 2.
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options);
