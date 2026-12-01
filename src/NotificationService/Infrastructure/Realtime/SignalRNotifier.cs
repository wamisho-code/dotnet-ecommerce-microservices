using Microsoft.AspNetCore.SignalR;
using NotificationService.Application.Dto;
using NotificationService.Application.Repository;

namespace NotificationService.Infrastructure.Realtime;

public class SignalRNotifier:IRealtimeNotifier
{
    private readonly IHubContext<NotificationHub, INotificationClient> _hubContext;
    private readonly ILogger<SignalRNotifier> _logger;
    public async Task NotifyUserAsync(Guid userId, OrderPlacedNotificationMessage message, CancellationToken cancellationToken)
    {
        await _hubContext.Clients.User(userId.ToString()).ReceiveNotification(message);
        _logger.LogInformation("Pushed '{{Type}}' notification to user {{UserId}}",message.Type,userId);
    }
}