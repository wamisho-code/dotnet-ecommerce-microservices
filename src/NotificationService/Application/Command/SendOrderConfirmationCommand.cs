using MediatR;

namespace NotificationService.Application.Command;

public record SendOrderConfirmationCommand(
    Guid OrderId,
    string CustomerEmail,
    int Quantity,
    DateTime CreatedAt
) : IRequest;
