using Microsoft.AspNetCore.SignalR.Client;
using Rezi.Contracts;

namespace Rezi;

// The SignalR connection to /hubs/live. Started after login (the hub needs the login cookie),
// stopped at logout. When a new year is imported, the server pushes "NewYearStanding" here.
public class LiveClient(ApiClient api) {
    HubConnection? connection;

    public async Task StartAsync() {
        await StopAsync();
        connection = new HubConnectionBuilder()
            .WithUrl(new Uri(ApiClient.Server, "hubs/live"), options => options.Cookies = api.Cookies)
            .WithAutomaticReconnect()
            .Build();

        connection.On<NewYearStanding>("NewYearStanding", message =>
            MainThread.BeginInvokeOnMainThread(async () =>
                await Shell.Current.DisplayAlertAsync("New results imported",
                    $"{message.Year}: your score \"{message.Label}\" ({message.Score}) would be #{message.Rank:N0} of {message.Total:N0}.",
                    "OK")));

        await connection.StartAsync();
    }

    public async Task StopAsync() {
        if (connection is null) return;
        await connection.DisposeAsync();
        connection = null;
    }
}
