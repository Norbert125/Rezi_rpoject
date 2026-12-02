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

        var years = rows
            .GroupBy(r => r.Year)
            .OrderBy(year => year.Key)
            .Select(year => new YearStanding(
                year.Key,
                ToDto(Standing.Of(score, year.Select(r => r.Score).ToList())),
                year.GroupBy(r => (r.Code, r.Name))
                    .OrderBy(county => county.Key.Name)
                    .Select(county => new CountyStanding(county.Key.Code, county.Key.Name,
                        ToDto(Standing.Of(score, county.Select(r => r.Score).ToList()))))
                    .ToList()))
            .ToList();

        return new StandingResponse(score, years);
    }

    static StandingDto ToDto(Standing s) => new(s.Ahead, s.Rank, s.Total, s.BetterThan, s.Band.ToString());
}
