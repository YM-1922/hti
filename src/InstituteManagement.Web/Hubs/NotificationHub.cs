using Microsoft.AspNetCore.SignalR;

namespace InstituteManagement.Web.Hubs;

public class NotificationHub : Hub
{
    public async Task BroadcastNotificationAsync(string title, string message, string type, string? targetRole = null)
    {
        await Clients.All.SendAsync("ReceiveNotification", title, message, type, targetRole);
    }
}
