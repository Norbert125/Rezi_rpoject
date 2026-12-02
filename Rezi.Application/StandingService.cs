using Microsoft.EntityFrameworkCore;
using Rezi.Contracts;
using Rezi.Domain;

namespace Rezi.Application;

public class StandingService(IAppDb db)
{
    public async Task<StandingResponse> GetAsync(int score, CancellationToken ct)
    {
        // Only the three columns we need (DTO projection), read-only (no change tracking).
        // ponytail: loads every year's scores (~7k rows per year) on each call; output caching comes in slice 8.
        var rows = await db.Results.AsNoTracking()
            .Select(r => new { r.Year, r.Score, r.County!.Code, r.County.Name })
            .ToListAsync(ct);

        // Total places per year (sum over all specialties).
        var placesPerYear = await db.Seats
            .GroupBy(s => s.Year)
            .Select(g => new { Year = g.Key, Total = g.Sum(s => s.Count) })
            .ToDictionaryAsync(p => p.Year, p => p.Total, ct);

        var years = rows
            .GroupBy(r => r.Year)
            .OrderBy(year => year.Key)
            .Select(year =>
            {
                var national = Standing.Of(score, year.Select(r => r.Score).ToList());
                return new YearStanding(
                    year.Key,
                    ToDto(national),
                    year.GroupBy(r => (r.Code, r.Name))
                        .OrderBy(county => county.Key.Name)
                        .Select(county => new CountyStanding(county.Key.Code, county.Key.Name,
                            ToDto(Standing.Of(score, county.Select(r => r.Score).ToList()))))
                        .ToList(),
                    placesPerYear.TryGetValue(year.Key, out var places) ? ToDto(PlacesCheck.Of(national.Rank, places)) : null);
            })
            .ToList();

        return new StandingResponse(score, years);
    }

    static StandingDto ToDto(Standing s) => new(s.Ahead, s.Rank, s.Total, s.BetterThan, s.Band.ToString());

    static PlacesDto ToDto(PlacesCheck p) => new(p.Total, p.GotPlace, p.LeftAtYourTurn);
}
