using Microsoft.EntityFrameworkCore;
using Rezi.Contracts;

namespace Rezi.Application;

public class RankingService(IAppDb db)
{
    public async Task<MetaResponse> GetMetaAsync(CancellationToken ct) => new(
        await db.Results.Select(r => r.Year).Distinct().OrderBy(y => y).ToListAsync(ct),
        await db.Counties.OrderBy(c => c.Name).Select(c => new CountyDto(c.Code, c.Name)).ToListAsync(ct));

    // Keyset pagination: instead of "skip 5000 rows", ask for "rank greater than the last one I saw".
    // The database jumps straight there with the (Year, Rank) index, so page 100 is as fast as page 1.
    // Ranks are unique within a year (the official "Pozitie"), so no row is skipped or repeated.
    public async Task<ResultsPage> GetPageAsync(int year, string? county, int afterRank, int limit, CancellationToken ct)
    {
        var query = db.Results.AsNoTracking().Where(r => r.Year == year && r.Rank > afterRank);
        if (!string.IsNullOrEmpty(county))
            query = query.Where(r => r.County!.Code == county);

        // Ask for one extra row: if it comes back, there is a next page.
        var items = await query
            .OrderBy(r => r.Rank)
            .Take(limit + 1)
            .Select(r => new ResultRow(r.Rank, r.ContestNo, r.County!.Code, r.Score, r.WeightedScore))
            .ToListAsync(ct);

        var hasMore = items.Count > limit;
        if (hasMore) items.RemoveAt(limit);

        return new ResultsPage(items, hasMore ? items[^1].Rank : null);
    }
}
