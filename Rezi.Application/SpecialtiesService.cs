using Microsoft.EntityFrameworkCore;
using Rezi.Contracts;

namespace Rezi.Application;

public class SpecialtiesService(IAppDb db)
{
    // Every specialty with its places per year, A–Z, plus the total per year.
    public async Task<SpecialtiesResponse> GetAsync(CancellationToken ct)
    {
        var seats = await db.Seats.AsNoTracking()
            .Select(s => new { s.Year, s.Specialty!.Name, s.Count })
            .ToListAsync(ct);

        var years = seats.Select(s => s.Year).Distinct().Order().ToList();

        var specialties = seats
            .GroupBy(s => s.Name)
            .OrderBy(g => g.Key)
            .Select(g => new SpecialtyPlaces(g.Key,
                years.Select(y => g.FirstOrDefault(s => s.Year == y)?.Count).ToList()))
            .ToList();

        var totals = years.Select(y => seats.Where(s => s.Year == y).Sum(s => s.Count)).ToList();

        return new SpecialtiesResponse(years, specialties, totals);
    }
}
