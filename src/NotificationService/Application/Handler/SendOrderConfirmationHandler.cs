using MediatR;
using NotificationService.Application.Command;
using NotificationService.Application.Repository;

namespace NotificationService.Application.Handler;

public class SendOrderConfirmationHandler:IRequestHandler<SendOrderConfirmationCommand>
{
    private readonly IEmailSenderRepository _emailSenderRepository;

    public SendOrderConfirmationHandler(IEmailSenderRepository emailSenderRepository)
    {
        _emailSenderRepository = emailSenderRepository;
    }

    public async Task Handle(SendOrderConfirmationCommand request, CancellationToken cancellationToken)
    {
        var subject = "Your order has been received";
        var body=  $"Thank you! Your order {request.OrderId} for {request.Quantity} item(s) " +
                   $"was placed on {request.CreatedAt:yyyy-MM-dd HH:mm} UTC.";
        await _emailSenderRepository.SendEmailAsync(
            to: request.CustomerEmail,
            subject: subject,
            body: body,
            cancellationToken: cancellationToken
        );
    }
}