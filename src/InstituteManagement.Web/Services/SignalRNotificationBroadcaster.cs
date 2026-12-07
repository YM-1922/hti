using InstituteManagement.Application.Interfaces;
using InstituteManagement.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace InstituteManagement.Web.Services;

public class SignalRNotificationBroadcaster : INotificationBroadcaster
{
    private readonly IHubContext<NotificationHub> _hubContext;
    public event Action<string, string, string, string?>? OnNotification;

    public SignalRNotificationBroadcaster(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task BroadcastAsync(string title, string message, string type = "Info", string? targetRole = null)
    {
        OnNotification?.Invoke(title, message, type, targetRole);
        await _hubContext.Clients.All.SendAsync("ReceiveNotification", title, message, type, targetRole);
    }
}
