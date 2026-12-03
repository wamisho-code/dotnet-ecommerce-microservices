using OrderService.Application.Command;
using OrderService.Domain;

namespace OrderService.Utility;

public class OrderObjectMappings
{
    public static Order ToOrder(CreateOrderDto dto,Guid buyerId)
    {
        return Order.Create(
            productId: dto.ProductId,
            sellerId:dto.SellerId,
            buyerId:buyerId,
            customerEmail: dto.Email,
            quantity: dto.Quantity
        );
    }

    public static CreateOrderCommand ToCreateOrderCommand(CreateOrderDto dto,Guid buyerId)
        => new CreateOrderCommand(dto,buyerId);

    public static VerifyProductRequestDto ToVerifyProductRequest(Guid productId, Guid sellerId)
        => new VerifyProductRequestDto(productId, sellerId);

}