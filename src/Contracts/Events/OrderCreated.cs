
namespace Contracts.Events;

public record OrderCreated(
    Guid OrderId,
    Guid ProductId,
    Guid SellerId,
    Guid BuyerId,
    int Quantity,
    string CustomerEmail,
    DateTime CreatedAt
);