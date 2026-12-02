using System.Security.Claims;
using Rezi.Application;
using Rezi.Contracts;

namespace Rezi.Api;

public static class ScoreEndpoints
{
    public static void MapScoreEndpoints(this IEndpointRouteBuilder api)
    {
        // Only logged-in users; every call works on the caller's own scores only.
        var scores = api.MapGroup("/scores").WithTags("My scores")
            .RequireAuthorization()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        // GET /api/v1/scores
        scores.MapGet("/", (ClaimsPrincipal user, SavedScoreService saved, CancellationToken ct) =>
                saved.ListAsync(UserId(user), ct))
            .WithSummary("Your saved scores, each with its national rank in every imported year.");

        // POST /api/v1/scores   { "label": "...", "score": 760 } → 201 Created
        scores.MapPost("/", async (SaveScoreRequest request, ClaimsPrincipal user, SavedScoreService saved, CancellationToken ct) =>
            {
                var id = await saved.AddAsync(UserId(user), request, ct);
                return TypedResults.Created($"/api/v1/scores/{id}", new { id });
            })
            .WithSummary("Save a score under a name (names are unique per user).")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);

        // DELETE /api/v1/scores/5 → 204, or 404 if it is not the caller's
        scores.MapDelete("/{id:int}", async (int id, ClaimsPrincipal user, SavedScoreService saved, CancellationToken ct) =>
            {
                await saved.DeleteAsync(UserId(user), id, ct);
                return TypedResults.NoContent();
            })
            .WithSummary("Delete one of your saved scores. Another user's score answers 404, same as a missing one.")
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    // Identity puts the user's id in the NameIdentifier claim of the login cookie.
    static string UserId(ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
