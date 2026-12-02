using System.Net.Http.Json;
using Rezi.Contracts;

namespace Rezi;

// The only class that talks to Rezi.Api.
public class ApiClient {
    // ponytail: fixed dev address of Rezi.Api (its "https" launch profile); make it configurable when deployed
    readonly HttpClient http = new() { BaseAddress = new Uri("https://localhost:7279/api/v1/") };

    // Throws HttpRequestException when the API is down or answers with an error.
    public async Task<StandingResponse> GetStandingAsync(int score) =>
        await http.GetFromJsonAsync<StandingResponse>($"standing?score={score}")
        ?? throw new HttpRequestException("Empty response from the API.");
}
