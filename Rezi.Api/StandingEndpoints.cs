using System.ComponentModel.DataAnnotations;
using Rezi.Application;

namespace Rezi.Api;

public static class StandingEndpoints
{
    public const int MaxScore = 950;   // assumed exam maximum (highest real score so far: 944)

    public static void MapStandingEndpoints(this IEndpointRouteBuilder api)
    {
        // GET /api/v1/standing?score=760
        api.MapGet("/standing", ([Range(0, MaxScore)] int score, StandingService standings, CancellationToken ct) =>
                standings.GetAsync(score, ct))
            .WithTags("Standing")
            .WithSummary("Where a score would have placed you: national rank, rank per county and the places check, for every imported year.")
            .ProducesValidationProblem();
    }
}
