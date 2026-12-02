using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Rezi;

public partial class MainViewModel(ApiClient api) : ObservableObject {
    [ObservableProperty]
    public partial string Status { get; set; } = "Checking the API…";

    [RelayCommand]
    async Task CheckApi() {
        Status = "Checking the API…";
        Status = await api.IsApiHealthyAsync()
            ? "API and database are running."
            : "API not reachable. Is Rezi.AppHost running?";
    }
}
