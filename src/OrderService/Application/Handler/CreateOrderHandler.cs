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

    public CreateOrderHandler(IOrderRepository orderRepository,
        IPublishEndpoint publishEndpoint)
    {
        _orderRepository = orderRepository;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var order = OrderObjectMappings.ToOrder(request.Dto);
            await _orderRepository.AddOrderAsync(order, cancellationToken);
            await _publishEndpoint.Publish(
                new OrderCreated(
                    OrderId: order.Id,
                    ProductId: order.ProductId,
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