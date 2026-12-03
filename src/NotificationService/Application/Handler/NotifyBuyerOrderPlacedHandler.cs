using MediatR;
using NotificationService.Application.Command;
using NotificationService.Application.Repository;
using NotificationService.Utlility;

namespace NotificationService.Application.Handler;

public class NotifyBuyerOrderPlacedHandler:IRequestHandler<NotifyBuyerOrderPlacedCommand>
{
    private readonly IRealtimeNotifier _notifier;
    private readonly ILogger<NotifyBuyerOrderPlacedHandler> _logger;

    public NotifyBuyerOrderPlacedHandler(IRealtimeNotifier notifier, ILogger<NotifyBuyerOrderPlacedHandler> logger)
    {
        _notifier = notifier;
        _logger = logger;
    }

    public async Task Handle(NotifyBuyerOrderPlacedCommand request, CancellationToken cancellationToken)
    {
        if (request.BuyerId!=Guid.Empty)
        {
            var buyerMessage = NotificationObjectMappings.ToBuyerNotifyMessage(request);
            await _notifier.NotifyUserAsync(request.BuyerId, buyerMessage, cancellationToken);
        }else
        {
            _logger.LogWarning("Order {OrderId} has no BuyerId, buyer not notified", request.OrderId);
        }
    }
}