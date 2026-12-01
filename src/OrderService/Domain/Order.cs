namespace OrderService.Domain;

public class Order
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public string CustomerEmail { get; private set; } = string.Empty;
    public DateTime CreatedAt { get;private set; }
    private Order(){}

    public static Order Create(Guid productId, int quantity, string customerEmail)
    {
        if (productId == Guid.Empty)
            throw OrderException.OrderException.NoProductIdFound();
        if (quantity <= 0)
            throw OrderException.OrderException.QuantityLessThanZero();
        if (string.IsNullOrWhiteSpace(customerEmail))
            throw OrderException.OrderException.NoEmailFound();
        return new Order
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Quantity = quantity,
            CustomerEmail = customerEmail,
            CreatedAt = DateTime.UtcNow
        };
    }
}