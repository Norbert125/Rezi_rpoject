using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rezi.Api;
using Rezi.Application;
using Rezi.Application.Imports;
using Rezi.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Aspire defaults: OpenTelemetry, health checks, service discovery.
builder.AddServiceDefaults();

// Registers AppDbContext for PostgreSQL using the "rezidb" connection string from Aspire.
// It also adds a database health check, so /health fails when the database is down.
builder.AddNpgsqlDbContext<AppDbContext>("rezidb");
builder.Services.AddScoped<IAppDb>(sp => sp.GetRequiredService<AppDbContext>());

builder.Services.AddScoped<RankingImporter>();
builder.Services.AddScoped<StandingService>();
builder.Services.AddScoped<RankingService>();
builder.Services.AddScoped<PlacesImporter>();
builder.Services.AddScoped<SpecialtiesService>();
builder.Services.AddScoped<SavedScoreService>();
builder.Services.AddScoped<NewYearAlerts>();
builder.Services.AddSingleton(TimeProvider.System);   // "now", replaceable in tests
builder.Services.AddSignalR();

// ASP.NET Core Identity: users and roles in PostgreSQL, login with a cookie.
builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Admin", policy => policy.RequireRole(AdminSeeder.Role));

// Rate limiting, two policies: "public" for the read-only data, "auth" to slow down password guessing.
// ponytail: partitioned by client IP; behind a reverse proxy add forwarded headers, or all clients share one IP.
builder.Services.AddRateLimiter(limiter =>
{
    limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    limiter.AddPolicy("public", http => RateLimitPartition.GetSlidingWindowLimiter(ClientIp(http),
        _ => new SlidingWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1), SegmentsPerWindow = 6 }));
    limiter.AddPolicy("auth", http => RateLimitPartition.GetFixedWindowLimiter(ClientIp(http),
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

// Output caching: the public data only changes on import, so answers are cached until then.
builder.Services.AddOutputCache();

builder.Services.AddProblemDetails();                              // every error is a ProblemDetails
builder.Services.AddExceptionHandler<DomainExceptionHandler>();    // domain errors → 400 / 404 / 409
builder.Services.AddValidation();                                  // [Range] etc. → 400 ValidationProblemDetails
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();   // empty error responses (401, 403, 429) also get a ProblemDetails body

using (var scope = app.Services.CreateScope())
{
    // In development: create/upgrade the database tables (and the county seed) on startup.
    if (app.Environment.IsDevelopment())
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();

    await AdminSeeder.SeedAsync(scope.ServiceProvider, app.Configuration, app.Logger);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // /openapi/v1.json
    app.MapScalarApiReference();    // /scalar
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();    // explicit, so it runs after UseStatusCodePages (401/403 then get a body too)
app.UseAuthorization();
app.UseOutputCache();
app.MapDefaultEndpoints();          // /health and /alive

var api = app.MapGroup("/api/v1");
api.MapAuthEndpoints();
api.MapImportEndpoints();
api.MapScoreEndpoints();

// Public, read-only data: rate limited and cached (tag "results", evicted by every import).
var publicData = api.MapGroup("")
    .RequireRateLimiting("public")
    .CacheOutput(policy => policy.Tag(ImportEndpoints.CacheTag))
    .ProducesProblem(StatusCodes.Status429TooManyRequests);
publicData.MapStandingEndpoints();
publicData.MapRankingEndpoints();

app.MapHub<LiveHub>("/hubs/live");

app.Run();

static string ClientIp(HttpContext http) => http.Connection.RemoteIpAddress?.ToString() ?? "unknown";
