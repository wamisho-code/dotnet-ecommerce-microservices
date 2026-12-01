using OrderService.Application.Command;
using OrderService.Domain;

namespace OrderService.Utility;

public class OrderObjectMappings
{
    public static Order ToOrder(CreateOrderDto dto)
    {
        return Order.Create(
            productId: dto.ProductId,
            customerEmail: dto.Email,
            quantity: dto.Quantity
        );
    }

    public static CreateOrderCommand ToCreateOrderCommand(CreateOrderDto dto)
        => new CreateOrderCommand(dto);
    
}