using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Rezi.Application;
using Rezi.Domain;

namespace Rezi.Infrastructure;

// IdentityDbContext adds the ASP.NET Core Identity tables (AspNetUsers, AspNetRoles, ...).
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser>(options), IAppDb
{
    public DbSet<County> Counties => Set<County>();
    public DbSet<Result> Results => Set<Result>();
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<SavedScore> SavedScores => Set<SavedScore>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        base.OnModelCreating(model);   // the Identity tables

        model.Entity<County>(county =>
        {
            county.HasIndex(c => c.Code).IsUnique();
            county.HasData(CountySeed.All);   // the counties go into the first migration
        });

        model.Entity<Result>(result =>
        {
            result.Property(r => r.WeightedScore).HasPrecision(9, 6);
            result.HasIndex(r => new { r.Year, r.ContestNo }).IsUnique();   // a candidate appears once per year
            result.HasIndex(r => new { r.Year, r.Score });                  // national standing
            result.HasIndex(r => new { r.Year, r.CountyId, r.Score });      // standing inside a county
            result.HasIndex(r => new { r.Year, r.Rank });                   // ranking list, page by page
        });

        model.Entity<Specialty>().HasIndex(s => s.Name).IsUnique();
        model.Entity<Seat>().HasIndex(s => new { s.Year, s.SpecialtyId }).IsUnique();   // one count per specialty per year

        model.Entity<SavedScore>(saved =>
        {
            saved.Property(s => s.Label).HasMaxLength(40);
            saved.HasIndex(s => new { s.UserId, s.Label }).IsUnique();     // labels are unique per user
            saved.HasOne<IdentityUser>().WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
