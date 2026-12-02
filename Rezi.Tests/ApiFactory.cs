using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace Rezi.Tests;

// Starts the real API in memory (WebApplicationFactory) against a real PostgreSQL
// running in a throwaway Docker container (Testcontainers). Docker must be running.
public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // Test-only admin account for the throwaway database.
    public const string AdminEmail = "admin@test.local";
    public const string AdminPassword = "Test!Admin123";

    readonly PostgreSqlContainer db = new PostgreSqlBuilder("postgres:17-alpine").Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:rezidb", db.GetConnectionString());
        builder.UseSetting("Admin:Email", AdminEmail);
        builder.UseSetting("Admin:Password", AdminPassword);
    }

    public Task InitializeAsync() => db.StartAsync();

    Task IAsyncLifetime.DisposeAsync() => db.DisposeAsync().AsTask();
}
