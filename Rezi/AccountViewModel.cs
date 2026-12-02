using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Rezi;

public partial class AccountViewModel(ApiClient api, LiveClient live) : ObservableObject {
    [ObservableProperty]
    public partial string Email { get; set; } = "";

    [ObservableProperty]
    public partial string Password { get; set; } = "";

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLoggedOut))]
    public partial bool IsLoggedIn { get; set; }

    [ObservableProperty]
    public partial string UserText { get; set; } = "";

    public bool IsLoggedOut => !IsLoggedIn;

    // Shows the current state (another page may have changed it).
    public void Refresh() {
        IsLoggedIn = api.CurrentUser is not null;
        UserText = api.CurrentUser is { } user ? $"Logged in as {user.Email}{(user.IsAdmin ? " (admin)" : "")}" : "";
    }

    [RelayCommand]
    async Task Login() => await Run(() => api.LoginAsync(Email, Password));

    // Creates the account, then logs in with it.
    [RelayCommand]
    async Task Register() => await Run(async () => await api.RegisterAsync(Email, Password) ?? await api.LoginAsync(Email, Password));

    [RelayCommand]
    async Task Logout() {
        await live.StopAsync();
        await api.LogoutAsync();
        Refresh();
    }

    async Task Run(Func<Task<string?>> action) {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password)) {
            Message = "Enter an email and a password.";
            return;
        }
        try {
            Message = await action() ?? "";
            Password = "";
            Refresh();
            if (IsLoggedIn) await live.StartAsync();   // listen for new-year alerts
        }
        catch (HttpRequestException) {
            Message = "The API is not reachable. Is Rezi.AppHost running?";
        }
    }
}
