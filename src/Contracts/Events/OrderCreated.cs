
namespace Contracts.Events;

public record OrderCreated(
    Guid OrderId,
    Guid ProductId,
    int Quantity,
    string CustomerEmail,
    DateTime CreatedAt
);