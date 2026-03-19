using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace VanguardFSM.NotificationService.Hubs;

[Authorize]
public class NotificationHub : Hub
{
    public async Task JoinDispatchGroup(string role)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, role);
    }
}

