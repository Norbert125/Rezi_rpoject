using System.ComponentModel.DataAnnotations;
using Rezi.Application;

namespace Rezi.Api;

public static class RankingEndpoints
{
    public static void MapRankingEndpoints(this IEndpointRouteBuilder api)
    {
        // GET /api/v1/meta
        api.MapGet("/meta", (RankingService ranking, CancellationToken ct) => ranking.GetMetaAsync(ct))
            .WithTags("Ranking")
            .WithSummary("The imported years and the list of counties, for the filters.");

        // GET /api/v1/specialties
        api.MapGet("/specialties", (SpecialtiesService specialties, CancellationToken ct) => specialties.GetAsync(ct))
            .WithTags("Ranking")
            .WithSummary("Residency places per specialty and year, with the yearly totals.");

        // GET /api/v1/results?year=2025&county=CJ&afterRank=0&limit=50
        api.MapGet("/results", (
                [Range(2000, 2100)] int year,
                [StringLength(3)] string? county,
                [Range(0, int.MaxValue)] int? afterRank,
                [Range(1, 200)] int? limit,
                RankingService ranking,
                CancellationToken ct) =>
                ranking.GetPageAsync(year, county, afterRank ?? 0, limit ?? 50, ct))
            .WithTags("Ranking")
            .WithSummary("One page of a year's ranking (keyset paging: pass the last rank you saw as afterRank).")
            .ProducesValidationProblem();
    }
}
