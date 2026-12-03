using MediatR;

namespace NotificationService.Application.Command;

public record NotifyBuyerOrderPlacedCommand(
    Guid OrderId,
    Guid BuyerId,
    Guid ProductId,
    int Quantity,
    DateTime CreatedAt) : IRequest;