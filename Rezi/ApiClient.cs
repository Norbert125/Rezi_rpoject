using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Rezi.Contracts;

namespace Rezi;

// The only class that talks to Rezi.Api. Registered as a singleton, so the login cookie
// (kept in the CookieContainer) is shared by every page until the app closes.
public class ApiClient {
    // ponytail: fixed dev address of Rezi.Api (its "https" launch profile); make it configurable when deployed
    public static readonly Uri Server = new("https://localhost:7279/");

    readonly HttpClient http;

    public ApiClient() {
        http = new HttpClient(new HttpClientHandler { CookieContainer = Cookies }) { BaseAddress = new Uri(Server, "api/v1/") };
    }

    // The login cookie lives here; the SignalR connection (LiveClient) sends the same cookie.
    public CookieContainer Cookies { get; } = new();

    // Who is logged in; null = nobody.
    public MeResponse? CurrentUser { get; private set; }

    public Task<List<SavedScoreDto>> GetScoresAsync() => Get<List<SavedScoreDto>>("scores");

    // Returns null on success, otherwise a message to show.
    public async Task<string?> AddScoreAsync(string label, int score) {
        var response = await http.PostAsJsonAsync("scores", new SaveScoreRequest { Label = label, Score = score });
        return response.IsSuccessStatusCode ? null : await ErrorText(response);
    }

    public async Task<string?> DeleteScoreAsync(int id) {
        var response = await http.DeleteAsync($"scores/{id}");
        return response.IsSuccessStatusCode ? null : await ErrorText(response);
    }

    public Task<StandingResponse> GetStandingAsync(int score) => Get<StandingResponse>($"standing?score={score}");

    public Task<MetaResponse> GetMetaAsync() => Get<MetaResponse>("meta");

    public Task<SpecialtiesResponse> GetSpecialtiesAsync() => Get<SpecialtiesResponse>("specialties");

    public Task<ResultsPage> GetResultsAsync(int year, string? county, int afterRank) =>
        Get<ResultsPage>($"results?year={year}&county={Uri.EscapeDataString(county ?? "")}&afterRank={afterRank}&limit=50");

    // Returns null on success, otherwise a message to show.
    public async Task<string?> LoginAsync(string email, string password) {
        var response = await http.PostAsJsonAsync("auth/login?useCookies=true", new { email, password });
        if (!response.IsSuccessStatusCode) return "Wrong email or password.";
        CurrentUser = await Get<MeResponse>("auth/me");
        return null;
    }

    public async Task<string?> RegisterAsync(string email, string password) {
        var response = await http.PostAsJsonAsync("auth/register", new { email, password });
        return response.IsSuccessStatusCode ? null : await ErrorText(response);
    }

    public async Task LogoutAsync() {
        await http.PostAsync("auth/logout", null);
        CurrentUser = null;
    }

    // kind is "rankings" or "places". Returns the message to show.
    public async Task<string> ImportAsync(string kind, int year, FileResult file) {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(year.ToString()), "year");
        await using var stream = await file.OpenReadAsync();
        form.Add(new StreamContent(stream), "file", file.FileName);

        var response = await http.PostAsync($"imports/{kind}", form);
        if (!response.IsSuccessStatusCode) return await ErrorText(response);

        var result = await response.Content.ReadFromJsonAsync<ImportResult>();
        return $"Imported {result!.Rows:N0} rows for {result.Year}.";
    }

    async Task<T> Get<T>(string url) =>
        await http.GetFromJsonAsync<T>(url) ?? throw new HttpRequestException("Empty response from the API.");

    // Turns an error response into one readable line (ProblemDetails "detail" or the first validation error).
    static async Task<string> ErrorText(HttpResponseMessage response) {
        if (response.StatusCode == HttpStatusCode.Unauthorized) return "Please log in first.";
        if (response.StatusCode == HttpStatusCode.Forbidden) return "Only admins can do this.";
        try {
            var problem = await response.Content.ReadFromJsonAsync<Problem>();
            return problem?.Detail ?? problem?.Errors?.Values.FirstOrDefault()?.FirstOrDefault() ?? problem?.Title
                ?? $"Error {(int)response.StatusCode}.";
        }
        catch (JsonException) {
            return $"Error {(int)response.StatusCode}.";
        }
    }

    record Problem(string? Title, string? Detail, Dictionary<string, string[]>? Errors);
}
