using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Rezi;

// One saved score as shown in the list: its ranks per year as one line of text.
public record SavedScoreRow(int Id, string Label, int Score, string Ranks);

public partial class MyScoresViewModel(ApiClient api) : ObservableObject {
    [ObservableProperty]
    public partial string Label { get; set; } = "";

    [ObservableProperty]
    public partial double Score { get; set; } = 760;

    [ObservableProperty]
    public partial List<SavedScoreRow> Scores { get; set; } = [];

    [ObservableProperty]
    public partial string Message { get; set; } = "";

    [RelayCommand]
    async Task Load() {
        if (api.CurrentUser is null) {
            Scores = [];
            Message = "Log in (Account tab) to save scores.";
            return;
        }
        await Try(async () => {
            Scores = (await api.GetScoresAsync())
                .Select(s => new SavedScoreRow(s.Id, s.Label, s.Score,
                    string.Join("  ·  ", s.Ranks.Select(r => $"{r.Year}: #{r.Rank:N0} of {r.Total:N0}"))))
                .ToList();
            Message = Scores.Count == 0 ? "No saved scores yet." : "";
        });
    }

    [RelayCommand]
    async Task Add() {
        if (string.IsNullOrWhiteSpace(Label)) {
            Message = "Give the score a name.";
            return;
        }
        await Try(async () => {
            var error = await api.AddScoreAsync(Label.Trim(), (int)Math.Round(Score));
            if (error is not null) { Message = error; return; }
            Label = "";
            await Load();
        });
    }

    [RelayCommand]
    async Task Delete(SavedScoreRow row) => await Try(async () => {
        Message = await api.DeleteScoreAsync(row.Id) ?? "";
        await Load();
    });

    async Task Try(Func<Task> action) {
        try { await action(); }
        catch (HttpRequestException) { Message = "The API is not reachable. Is Rezi.AppHost running?"; }
    }
}
