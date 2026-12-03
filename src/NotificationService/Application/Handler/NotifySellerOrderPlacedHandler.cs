using MediatR;
using NotificationService.Application.Command;
using NotificationService.Application.Repository;
using NotificationService.Utlility;

namespace NotificationService.Application.Handler;

public class NotifySellerOrderPlacedHandler:IRequestHandler<NotifySellerOrderPlacedCommand>
{
    private readonly IRealtimeNotifier _notifier;
    private readonly ILogger<NotifySellerOrderPlacedHandler> _logger;

    public NotifySellerOrderPlacedHandler(IRealtimeNotifier notifier, ILogger<NotifySellerOrderPlacedHandler> logger)
    {
        _notifier = notifier;
        _logger = logger;
    }

    public async Task Handle(NotifySellerOrderPlacedCommand request, CancellationToken cancellationToken)
    {
        if (request.SellerId != Guid.Empty)
        {
            var sellerMessage = NotificationObjectMappings.ToSellerNotifyMessage(request);
            await _notifier.NotifyUserAsync(request.SellerId, sellerMessage, cancellationToken);
        }else
        {
            _logger.LogWarning("Order {OrderId} has no SellerId, seller not notified", request.OrderId);
        }
        
    }
}