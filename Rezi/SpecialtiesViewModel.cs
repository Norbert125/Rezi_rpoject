using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Rezi;

// One line of the table: the specialty and its places per year ("–" when not offered that year).
public record SpecialtyRow(string Name, List<string> Cells);

public partial class SpecialtiesViewModel(ApiClient api) : ObservableObject {
    [ObservableProperty]
    public partial List<int> Years { get; set; } = [];

    [ObservableProperty]
    public partial List<SpecialtyRow> Rows { get; set; } = [];

    [ObservableProperty]
    public partial List<string> Totals { get; set; } = [];

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    [RelayCommand]
    async Task Load() {
        try {
            var response = await api.GetSpecialtiesAsync();
            Years = response.Years;
            Rows = response.Specialties
                .Select(s => new SpecialtyRow(s.Name, s.PlacesPerYear.Select(p => p?.ToString("N0") ?? "–").ToList()))
                .ToList();
            Totals = response.Totals.Select(t => t.ToString("N0")).ToList();
            Message = Years.Count == 0 ? "No places imported yet." : "";
        }
        catch (HttpRequestException) {
            Message = "The API is not reachable. Is Rezi.AppHost running?";
        }
    }
}
