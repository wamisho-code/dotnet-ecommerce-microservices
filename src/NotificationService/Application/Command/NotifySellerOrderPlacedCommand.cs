using MediatR;

namespace NotificationService.Application.Command;

public record NotifySellerOrderPlacedCommand(
    Guid OrderId,
    Guid SellerId,
    Guid ProductId,
    int Quantity,
    DateTime CreatedAt) : IRequest;