using Microsoft.EntityFrameworkCore;
using Rezi.Domain;

namespace Rezi.Application.Imports;

// Imports one year's ranking. Importing the same year again replaces it.
public class RankingImporter(IAppDb db)
{
    public async Task<int> ImportAsync(int year, Stream csv, CancellationToken ct)
    {
        var rows = RankingCsv.Parse(csv);
        var countyIds = await db.Counties.ToDictionaryAsync(c => c.Code, c => c.Id, ct);

        var results = rows.Select(r => new Result
        {
            Year = year,
            Rank = r.Rank,
            ContestNo = r.ContestNo,
            CountyId = countyIds.TryGetValue(r.CountyCode, out var id)
                ? id : throw new DomainValidationException($"Line {r.Line}: unknown county '{r.CountyCode}'."),
            Score = r.Score,
            WeightedScore = r.WeightedScore,
        }).ToList();

        // Delete the old rows and insert the new ones in ONE transaction: either the whole new year is in,
        // or nothing changed. Aspire turns on automatic retries for the database, and a retry must repeat
        // the whole transaction, so the transaction is started inside the execution strategy.
        await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            await db.Results.Where(r => r.Year == year).ExecuteDeleteAsync(ct);
            db.Results.AddRange(results);
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        });

        return results.Count;
    }
}
