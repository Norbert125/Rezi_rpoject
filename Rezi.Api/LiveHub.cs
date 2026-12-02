using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Rezi.Application;

namespace Rezi.Api;

// SignalR hub at /hubs/live. Only the server sends messages; clients just listen.
// [Authorize]: only logged-in users can connect, so messages can be addressed to one user.
[Authorize]
public class LiveHub : Hub;

// Sends every saved score's owner their new rank after a ranking import.
public class NewYearAlerts(IHubContext<LiveHub> hub, SavedScoreService saved)
{
    public async Task SendAsync(int year, CancellationToken ct)
    {
        foreach (var (userId, message) in await saved.NewYearMessagesAsync(year, ct))
            await hub.Clients.User(userId).SendAsync("NewYearStanding", message, ct);   // only to the owner
    }
}
