using Contracts.Events;
using MassTransit;
using MediatR;
using ProductService.Utility;

namespace ProductService.Messaging;

public class OrderCreatedConsumer:IConsumer<OrderCreated>
{
    private readonly ILogger<OrderCreatedConsumer> _logger;
    private readonly IMediator _mediator;

    public OrderCreatedConsumer(ILogger<OrderCreatedConsumer> logger, IMediator mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }

    public async Task Consume(ConsumeContext<OrderCreated> context)
    {
        var message = context.Message;
        var command = ProductObjectMappings.ToUpdateStockCommand(message);
        await _mediator.Send(command);
    }
}