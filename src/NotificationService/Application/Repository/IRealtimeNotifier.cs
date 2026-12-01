using NotificationService.Application.Dto;

namespace NotificationService.Application.Repository;

public interface IRealtimeNotifier
{
    Task NotifyUserAsync(Guid userId, 
        OrderPlacedNotificationMessage message
        , CancellationToken cancellationToken);
}