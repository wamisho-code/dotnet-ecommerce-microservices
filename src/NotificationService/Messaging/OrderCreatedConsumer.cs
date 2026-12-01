using Contracts.Events;
using MassTransit;
using MediatR;
using NotificationService.Utlility;

namespace NotificationService.Messaging;

public class OrderCreatedConsumer:IConsumer<OrderCreated>
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(IMediator mediator, ILogger<OrderCreatedConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreated> context)
    {
        var message = context.Message;
        _logger.LogInformation(
            "Received OrderCreated: OrderId={OrderId}, MessageId={MessageId}",
            message.OrderId, context.MessageId);
        var command = NotificationObjectMappings.ToOrderConfirmationCommand(message);
        await _mediator.Send(command,context.CancellationToken);
    }
}