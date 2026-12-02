using Rezi.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Aspire defaults: OpenTelemetry, health checks, service discovery.
builder.AddServiceDefaults();

// Registers AppDbContext for PostgreSQL using the "rezidb" connection string from Aspire.
// It also adds a database health check, so /health fails when the database is down.
builder.AddNpgsqlDbContext<AppDbContext>("rezidb");

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // /openapi/v1.json
    app.MapScalarApiReference();    // /scalar
}

app.UseHttpsRedirection();
app.MapDefaultEndpoints();          // /health and /alive

app.Run();
