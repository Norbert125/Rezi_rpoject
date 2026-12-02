using System.Net.Http.Json;
using Rezi.Contracts;

namespace Rezi;

// The only class that talks to Rezi.Api.
public class ApiClient {
    // ponytail: fixed dev address of Rezi.Api (its "https" launch profile); make it configurable when deployed
    readonly HttpClient http = new() { BaseAddress = new Uri("https://localhost:7279/api/v1/") };

    // Throws HttpRequestException when the API is down or answers with an error.
    public Task<StandingResponse> GetStandingAsync(int score) => Get<StandingResponse>($"standing?score={score}");

    public Task<MetaResponse> GetMetaAsync() => Get<MetaResponse>("meta");

    public Task<SpecialtiesResponse> GetSpecialtiesAsync() => Get<SpecialtiesResponse>("specialties");

    public Task<ResultsPage> GetResultsAsync(int year, string? county, int afterRank) =>
        Get<ResultsPage>($"results?year={year}&county={Uri.EscapeDataString(county ?? "")}&afterRank={afterRank}&limit=50");

    async Task<T> Get<T>(string url) =>
        await http.GetFromJsonAsync<T>(url) ?? throw new HttpRequestException("Empty response from the API.");
}
