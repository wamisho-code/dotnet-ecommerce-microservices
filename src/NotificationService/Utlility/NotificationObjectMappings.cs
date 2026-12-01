using Contracts.Events;
using NotificationService.Application.Command;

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
}