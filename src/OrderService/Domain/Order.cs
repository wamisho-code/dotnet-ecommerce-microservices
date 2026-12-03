namespace OrderService.Domain;

public class Order
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid SellerId { get; private set; }
    public Guid BuyerId { get; private set; }

    public int Quantity { get; private set; }
    public string CustomerEmail { get; private set; } = string.Empty;
    public DateTime CreatedAt { get;private set; }
    private Order(){}

    public static Order Create(Guid productId, int quantity,
        Guid sellerId,Guid buyerId,string customerEmail)
    {
        if (sellerId == Guid.Empty)
            throw OrderException.OrderException.NoSellerIdFound();
        if (productId == Guid.Empty)
            throw OrderException.OrderException.NoProductIdFound();
        if (buyerId == Guid.Empty)
            throw OrderException.OrderException.NoBuyerIdFound();
        if (quantity <= 0)
            throw OrderException.OrderException.QuantityLessThanZero();
        if (string.IsNullOrWhiteSpace(customerEmail))
            throw OrderException.OrderException.NoEmailFound();
        return new Order
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            SellerId = sellerId,
            BuyerId = buyerId,
            Quantity = quantity,
            CustomerEmail = customerEmail,
            CreatedAt = DateTime.UtcNow
        };
    }
}