namespace NotificationService.Application.Dto;

public record OrderPlacedNotificationMessage(
    string Type,
    string Title,
    string Message,
    DateTime CreatedAt
    );