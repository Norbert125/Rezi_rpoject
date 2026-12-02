using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Rezi.Application.Imports;
using Rezi.Contracts;
using Rezi.Domain;

namespace Rezi.Api;

public static class ImportEndpoints
{
    public const string CacheTag = "results";       // the cached public data; cleared after every import
    const long MaxCsvBytes = 5 * 1024 * 1024;       // a year's ranking is about 400 KB

    public static void MapImportEndpoints(this IEndpointRouteBuilder api)
    {
        var imports = api.MapGroup("/imports").WithTags("Imports")
            .RequireAuthorization("Admin")   // only admins may replace data
            .DisableAntiforgery()            // the client is a native app, not a browser form
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        // POST /api/v1/imports/rankings   form fields: year, file
        imports.MapPost("/rankings", async (
                [FromForm, Range(2000, 2100)] int year, IFormFile file, RankingImporter importer, NewYearAlerts alerts,
                IOutputCacheStore cache, CancellationToken ct) =>
            {
                CheckCsvFile(file);
                await using var stream = file.OpenReadStream();
                var rows = await importer.ImportAsync(year, stream, ct);
                await cache.EvictByTagAsync(CacheTag, ct);   // cached standings and lists are now out of date
                await alerts.SendAsync(year, ct);            // SignalR: tell users with saved scores their new rank
                return TypedResults.Ok(new ImportResult(year, rows));
            })
            .WithSummary("Admin: replace one year's ranking with a CSV file (form fields: year, file).");

        // POST /api/v1/imports/places   form fields: year, file
        imports.MapPost("/places", async (
                [FromForm, Range(2000, 2100)] int year, IFormFile file, PlacesImporter importer,
                IOutputCacheStore cache, CancellationToken ct) =>
            {
                CheckCsvFile(file);
                await using var stream = file.OpenReadStream();
                var rows = await importer.ImportAsync(year, stream, ct);
                await cache.EvictByTagAsync(CacheTag, ct);
                return TypedResults.Ok(new ImportResult(year, rows));
            })
            .WithSummary("Admin: replace one year's places per specialty with a CSV file (form fields: year, file).");
    }

    // Size and type checks. The content check (header line) happens in the CSV parsers.
    static void CheckCsvFile(IFormFile file)
    {
        if (file.Length == 0 || file.Length > MaxCsvBytes)
            throw new DomainValidationException("The file must be between 1 byte and 5 MB.");
        if (!string.Equals(Path.GetExtension(file.FileName), ".csv", StringComparison.OrdinalIgnoreCase))
            throw new DomainValidationException("Only .csv files are accepted.");
    }
}
