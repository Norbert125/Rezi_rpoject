using System.ComponentModel.DataAnnotations;
using Rezi.Application;

namespace Rezi.Api;

public static class RankingEndpoints
{
    public static void MapRankingEndpoints(this IEndpointRouteBuilder api)
    {
        // GET /api/v1/meta
        api.MapGet("/meta", (RankingService ranking, CancellationToken ct) => ranking.GetMetaAsync(ct))
            .WithTags("Ranking");

        // GET /api/v1/specialties
        api.MapGet("/specialties", (SpecialtiesService specialties, CancellationToken ct) => specialties.GetAsync(ct))
            .WithTags("Ranking");

        // GET /api/v1/results?year=2025&county=CJ&afterRank=0&limit=50
        api.MapGet("/results", (
                [Range(2000, 2100)] int year,
                [StringLength(3)] string? county,
                [Range(0, int.MaxValue)] int? afterRank,
                [Range(1, 200)] int? limit,
                RankingService ranking,
                CancellationToken ct) =>
                ranking.GetPageAsync(year, county, afterRank ?? 0, limit ?? 50, ct))
            .WithTags("Ranking");
    }
}
