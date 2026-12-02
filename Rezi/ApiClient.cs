namespace Rezi;

// The only class that talks to Rezi.Api.
public class ApiClient {
    // ponytail: fixed dev address of Rezi.Api (its "https" launch profile); make it configurable when deployed
    readonly HttpClient http = new() { BaseAddress = new Uri("https://localhost:7279/") };

    public async Task<bool> IsApiHealthyAsync() {
        try {
            var response = await http.GetAsync("health");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException) {
            return false; // API not running or not reachable
        }
    }
}
