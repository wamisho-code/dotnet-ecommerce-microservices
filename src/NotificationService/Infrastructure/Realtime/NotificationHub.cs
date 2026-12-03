using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace NotificationService.Infrastructure.Realtime;
[Authorize]
public class NotificationHub:Hub<INotificationClient>
{
    private readonly ILogger<NotificationHub> _logger;

    public NotificationHub(ILogger<NotificationHub> logger)
    {
        _logger = logger;
    }

    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation("User {UserId} connected (connection {ConnectionId})",
            Context.UserIdentifier, Context.ConnectionId);
        ;
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("User {UserId} disconnected (connection {ConnectionId})",
            Context.UserIdentifier,Context.ConnectionId
            );
        await base.OnDisconnectedAsync(exception);
    }
}