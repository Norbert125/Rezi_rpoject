using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Rezi.Contracts;

namespace Rezi.Tests;

// End-to-end tests through HTTP: real endpoints, real auth, real PostgreSQL.
// One database for the whole class (the factory is shared); each test uses its own year or users.
public class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    const string Header = "Pozitie,Nr_Concurs,Judet,Nume_Prenume,Scor_Simplu,Scor_Ponderat,source_file";

    HttpClient NewClient() => factory.CreateClient();   // each client keeps its own login cookie

    async Task<HttpClient> LoggedIn(string email, string password, bool register = true)
    {
        var client = NewClient();
        if (register)
            (await client.PostAsJsonAsync("/api/v1/auth/register", new { email, password })).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync("/api/v1/auth/login?useCookies=true", new { email, password })).EnsureSuccessStatusCode();
        return client;
    }

    static MultipartFormDataContent CsvForm(int year, string csv) => new()
    {
        { new StringContent(year.ToString()), "year" },
        { new ByteArrayContent(Encoding.UTF8.GetBytes(csv)), "file", "ranking.csv" },
    };

    [Fact]
    public async Task Imported_ranking_gives_the_expected_standing()
    {
        var admin = await LoggedIn(ApiFactory.AdminEmail, ApiFactory.AdminPassword, register: false);
        var csv = $"{Header}\n1,11,CJ,A,900,1,1\n2,12,B,B,800,1,1\n3,13,CJ,C,700,1,1\n4,14,B,D,600,1,1\n";

        var import = await admin.PostAsync("/api/v1/imports/rankings", CsvForm(2031, csv));
        Assert.Equal(HttpStatusCode.OK, import.StatusCode);

        var standing = await NewClient().GetFromJsonAsync<StandingResponse>("/api/v1/standing?score=750");
        var year = standing!.Years.Single(y => y.Year == 2031);
        Assert.Equal((2, 3, 4), (year.National.Ahead, year.National.Rank, year.National.Total));   // 900 and 800 ahead
        Assert.Equal(2, year.Counties.Single(c => c.Code == "CJ").Standing.Rank);                  // only 900 ahead in CJ
    }

    [Fact]
    public async Task Import_is_admins_only()
    {
        var csv = $"{Header}\n1,1,B,X,900,1,1\n";
        var anonymous = await NewClient().PostAsync("/api/v1/imports/rankings", CsvForm(2032, csv));
        var student = await LoggedIn("student.import@test.local", "Test!Student1");
        var notAdmin = await student.PostAsync("/api/v1/imports/rankings", CsvForm(2032, csv));

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notAdmin.StatusCode);
    }

    [Fact]
    public async Task A_user_cannot_delete_another_users_saved_score()
    {
        var alice = await LoggedIn("alice@test.local", "Test!Alice1");
        var bob = await LoggedIn("bob@test.local", "Test!Bob123");
        var created = await alice.PostAsJsonAsync("/api/v1/scores", new { label = "Mock", score = 760 });
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

        var bobDeletes = await bob.DeleteAsync($"/api/v1/scores/{id}");
        var aliceStillHasIt = await alice.GetFromJsonAsync<List<SavedScoreDto>>("/api/v1/scores");

        Assert.Equal(HttpStatusCode.NotFound, bobDeletes.StatusCode);   // looks the same as a missing score
        Assert.Single(aliceStillHasIt!);
    }

    [Fact]
    public async Task Score_out_of_range_returns_validation_problem()
    {
        var response = await NewClient().GetAsync("/api/v1/standing?score=-1");
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(problem.GetProperty("errors").TryGetProperty("score", out _));
    }
}
