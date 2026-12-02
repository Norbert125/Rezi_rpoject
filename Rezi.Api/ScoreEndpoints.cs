using System.Security.Claims;
using Rezi.Application;
using Rezi.Contracts;

namespace Rezi.Api;

public static class ScoreEndpoints
{
    public static void MapScoreEndpoints(this IEndpointRouteBuilder api)
    {
        // Only logged-in users; every call works on the caller's own scores only.
        var scores = api.MapGroup("/scores").WithTags("My scores").RequireAuthorization();

        // GET /api/v1/scores
        scores.MapGet("/", (ClaimsPrincipal user, SavedScoreService saved, CancellationToken ct) =>
            saved.ListAsync(UserId(user), ct));

        // POST /api/v1/scores   { "label": "...", "score": 760 } → 201 Created
        scores.MapPost("/", async (SaveScoreRequest request, ClaimsPrincipal user, SavedScoreService saved, CancellationToken ct) =>
            {
                var id = await saved.AddAsync(UserId(user), request, ct);
                return TypedResults.Created($"/api/v1/scores/{id}", new { id });
            })
            .ProducesProblem(StatusCodes.Status409Conflict);

        // DELETE /api/v1/scores/5 → 204, or 404 if it is not the caller's
        scores.MapDelete("/{id:int}", async (int id, ClaimsPrincipal user, SavedScoreService saved, CancellationToken ct) =>
            {
                await saved.DeleteAsync(UserId(user), id, ct);
                return TypedResults.NoContent();
            })
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    // Identity puts the user's id in the NameIdentifier claim of the login cookie.
    static string UserId(ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
