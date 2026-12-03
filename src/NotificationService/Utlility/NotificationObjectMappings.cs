using Contracts.Events;
using NotificationService.Application.Command;
using NotificationService.Application.Dto;

namespace NotificationService.Utlility;

public class NotificationObjectMappings
{
    public static SendOrderConfirmationCommand ToOrderConfirmationCommand(OrderCreated message)
    {
        return new SendOrderConfirmationCommand(
            OrderId: message.OrderId,
            CustomerEmail: message.CustomerEmail,
            Quantity: message.Quantity,
            CreatedAt: message.CreatedAt
        );
    }

    public static OrderPlacedNotificationMessage ToSellerNotifyMessage(NotifySellerOrderPlacedCommand request)
    {
        var shortId = request.OrderId.ToString()[..8];

        return new OrderPlacedNotificationMessage(
                Type: "OrderPlaced",
                Title: "New order received 🛒",
                Message: $"Order {shortId}: {request.Quantity} item(s) of " +
                         $"product {request.ProductId.ToString()[..8]}.",
                CreatedAt: request.CreatedAt);
    }
    public static OrderPlacedNotificationMessage ToBuyerNotifyMessage(NotifyBuyerOrderPlacedCommand request)
    {
        var shortId = request.OrderId.ToString()[..8];

        return new OrderPlacedNotificationMessage(
            Type: "OrderConfirmed",
            Title: "Order placed",
            Message: $"Your order {shortId} was placed successfully.",
            CreatedAt: request.CreatedAt);
    }

    public static NotifySellerOrderPlacedCommand ToNotifySellerCommand(OrderCreated message)
    {
        return new NotifySellerOrderPlacedCommand(
            OrderId: message.OrderId,
            SellerId: message.SellerId,
            ProductId: message.ProductId,
            Quantity: message.Quantity,
            CreatedAt: message.CreatedAt
        );
    }
    public static NotifyBuyerOrderPlacedCommand ToNotifyBuyerCommand(OrderCreated message)
    {
        return new NotifyBuyerOrderPlacedCommand(
            OrderId: message.OrderId,
            BuyerId: message.BuyerId,
            ProductId: message.ProductId,
            Quantity: message.Quantity,
            CreatedAt: message.CreatedAt
        );
    }
    
}