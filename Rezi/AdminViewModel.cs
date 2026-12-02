using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Rezi;

public partial class AdminViewModel(ApiClient api) : ObservableObject {
    static readonly FilePickerFileType CsvFiles = new(new Dictionary<DevicePlatform, IEnumerable<string>> {
        [DevicePlatform.WinUI] = [".csv"],
    });

    [ObservableProperty]
    public partial int Year { get; set; } = 2025;

    [ObservableProperty]
    public partial bool IsAdmin { get; set; }

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    // The page is only useful for admins; the API checks it again on every import.
    public void Refresh() {
        IsAdmin = api.CurrentUser?.IsAdmin == true;
        Message = IsAdmin ? "" : "Log in with an admin account (Account tab) to import data.";
    }

    [RelayCommand]
    Task ImportRankings() => Import("rankings", "Pick the ranking CSV");

    [RelayCommand]
    Task ImportPlaces() => Import("places", "Pick the places (locuri) CSV");

    async Task Import(string kind, string title) {
        var file = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = title, FileTypes = CsvFiles });
        if (file is null) return;   // cancelled

        Message = $"Importing {file.FileName}…";
        try {
            Message = await api.ImportAsync(kind, Year, file);
        }
        catch (HttpRequestException) {
            Message = "The API is not reachable. Is Rezi.AppHost running?";
        }
    }
}
