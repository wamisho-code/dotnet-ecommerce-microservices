using NotificationService.Application.Dto;

namespace NotificationService.Infrastructure.Realtime;

public interface INotificationClient
{
    Task ReceiveNotification(OrderPlacedNotificationMessage message);
}