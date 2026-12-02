using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Rezi.Contracts;

namespace Rezi;

// One line of the county grid: the county and one cell per year.
public record CountyRow(string Name, List<Cell> Cells);

// Band is "Green", "Amber", "Gray", or "None" when the county had no candidates that year.
public record Cell(string Text, string Band);

public partial class ScoreViewModel(ApiClient api) : ObservableObject {
    const int MaxScore = 950;

    [ObservableProperty]
    public partial double Score { get; set; } = 700;

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    [ObservableProperty]
    public partial List<YearStanding> Years { get; set; } = [];

    [ObservableProperty]
    public partial YearStanding? SelectedYear { get; set; }

    [ObservableProperty]
    public partial List<CountyRow> Rows { get; set; } = [];

    [ObservableProperty]
    public partial string PlacesText { get; set; } = "";

    // The places line follows the selected year.
    partial void OnSelectedYearChanged(YearStanding? value) =>
        PlacesText = value?.Places is not { } p ? ""
            : p.GotPlace ? $"{p.Total:N0} residency places in {value.Year}: your rank would have got one ({p.LeftAtYourTurn:N0} still free at your turn)."
            : $"{p.Total:N0} residency places in {value.Year}: your rank would not have been enough.";

    // The slider gives fractions; scores are whole numbers.
    partial void OnScoreChanged(double value) {
        var rounded = Math.Round(value);
        if (rounded != value) Score = rounded;
    }

    [RelayCommand]
    async Task Load() {
        if (Score < 0 || Score > MaxScore) {
            Message = $"The score must be between 0 and {MaxScore}.";
            return;
        }

        try {
            var response = await api.GetStandingAsync((int)Score);
            var previousYear = SelectedYear?.Year;

            Years = response.Years;
            SelectedYear = Years.FirstOrDefault(y => y.Year == previousYear) ?? Years.LastOrDefault();
            Rows = BuildRows(Years);
            Message = Years.Count == 0 ? "No results imported yet." : "";
        }
        catch (HttpRequestException) {
            Message = "The API is not reachable. Is Rezi.AppHost running?";
        }
    }

    // Counties as rows (A–Z), years as columns. A county missing in a year gets a "–" cell.
    static List<CountyRow> BuildRows(List<YearStanding> years) =>
        years.SelectMany(y => y.Counties)
            .DistinctBy(c => c.Code)
            .OrderBy(c => c.Name)
            .Select(county => new CountyRow(county.Name, years.Select(year =>
                year.Counties.FirstOrDefault(c => c.Code == county.Code)?.Standing is { } s
                    ? new Cell($"{s.Rank:N0} / {s.Total:N0}", s.Band)
                    : new Cell("–", "None")).ToList()))
            .ToList();
}
