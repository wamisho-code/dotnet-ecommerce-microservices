using Contracts.Events;
using MassTransit;
using MediatR;
using OrderService.Application.Command;
using OrderService.Application.Repository;
using OrderService.Domain.OrderException;
using OrderService.Utility;

namespace OrderService.Application.Handler;

public class CreateOrderHandler:IRequestHandler<CreateOrderCommand,Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IProductServiceCommunicate _productServiceCommunicate;

    public CreateOrderHandler(IOrderRepository orderRepository,
        IPublishEndpoint publishEndpoint,IProductServiceCommunicate productServiceCommunicate)
    {
        _orderRepository = orderRepository;
        _publishEndpoint = publishEndpoint;
        _productServiceCommunicate = productServiceCommunicate;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = OrderObjectMappings.ToVerifyProductRequest(request.Dto.ProductId, request.Dto.SellerId);
            var productExist = await _productServiceCommunicate
                .VerifyProductAsync(requestDto, cancellationToken);
            if (!productExist)
                throw OrderException.NoProductIdFound();

            var order = OrderObjectMappings.ToOrder(request.Dto,request.BuyerId);
            await _orderRepository.AddOrderAsync(order, cancellationToken);
            await _publishEndpoint.Publish(
                new OrderCreated(
                    OrderId: order.Id,
                    ProductId: order.ProductId,
                    BuyerId:order.BuyerId,
                    SellerId:order.SellerId,
                    Quantity: order.Quantity,
                    CustomerEmail: order.CustomerEmail,
                    CreatedAt: order.CreatedAt
                ),
                cancellationToken
            );
            return order.Id;

        }
        catch (OrderException oe)
        {
            throw;
        }
        catch (Exception e)
        {
            throw OrderException.SomethingWentWrong(e);
        }
    }
}