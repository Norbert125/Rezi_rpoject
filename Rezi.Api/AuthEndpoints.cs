using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Rezi.Contracts;

namespace Rezi.Api;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder api)
    {
        var auth = api.MapGroup("/auth").WithTags("Auth")
            .RequireRateLimiting("auth")   // at most 10 calls per minute per client (slows password guessing)
            .ProducesProblem(StatusCodes.Status429TooManyRequests);

        // Built into ASP.NET Core Identity: POST /register, POST /login?useCookies=true, and more.
        auth.MapIdentityApi<IdentityUser>();

        // POST /api/v1/auth/logout → deletes the login cookie.
        auth.MapPost("/logout", async (SignInManager<IdentityUser> signIn) =>
            {
                await signIn.SignOutAsync();
                return TypedResults.NoContent();
            })
            .RequireAuthorization()
            .WithSummary("Log out (deletes the login cookie).")
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        // GET /api/v1/auth/me → who is logged in, and whether they are an admin.
        auth.MapGet("/me", (ClaimsPrincipal user) =>
                new MeResponse(user.Identity?.Name ?? "", user.IsInRole(AdminSeeder.Role)))
            .RequireAuthorization()
            .WithSummary("Who is logged in, and whether they are an admin.")
            .ProducesProblem(StatusCodes.Status401Unauthorized);
    }
}
