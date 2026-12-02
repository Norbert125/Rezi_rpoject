using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Rezi.Contracts;

namespace Rezi;

public partial class RankingViewModel(ApiClient api) : ObservableObject {
    static readonly CountyDto AllCounties = new("", "All counties");
    int? nextAfterRank;   // where the next page starts; null = no more pages

    [ObservableProperty]
    public partial List<int> Years { get; set; } = [];

    [ObservableProperty]
    public partial int SelectedYearIndex { get; set; } = -1;

    [ObservableProperty]
    public partial List<CountyDto> Counties { get; set; } = [];

    [ObservableProperty]
    public partial CountyDto? SelectedCounty { get; set; }

    [ObservableProperty]
    public partial bool HasMore { get; set; }

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    public ObservableCollection<ResultRow> Rows { get; } = [];

    // Fills the filters, then shows the newest year.
    public async Task InitAsync() {
        try {
            var meta = await api.GetMetaAsync();
            Years = meta.Years;
            Counties = [AllCounties, .. meta.Counties];
            SelectedCounty = AllCounties;
            SelectedYearIndex = Years.Count - 1;
            await Show();
        }
        catch (HttpRequestException) {
            Message = "The API is not reachable. Is Rezi.AppHost running?";
        }
    }

    // Starts the list again from the top with the current filters.
    [RelayCommand]
    async Task Show() {
        Rows.Clear();
        nextAfterRank = 0;
        await LoadMore();
    }

    [RelayCommand]
    async Task LoadMore() {
        if (SelectedYearIndex < 0 || nextAfterRank is not int after) {
            Message = Years.Count == 0 ? "No results imported yet." : "";
            return;
        }

        try {
            var page = await api.GetResultsAsync(Years[SelectedYearIndex], SelectedCounty?.Code, after);
            foreach (var row in page.Items) Rows.Add(row);
            nextAfterRank = page.NextAfterRank;
            HasMore = nextAfterRank is not null;
            Message = Rows.Count == 0 ? "No candidates for this filter." : "";
        }
        catch (HttpRequestException) {
            Message = "The API is not reachable. Is Rezi.AppHost running?";
        }
    }
}
