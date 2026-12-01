namespace NotificationService.Application.Repository;

public interface IEmailSenderRepository
{
    Task SendEmailAsync(string to, string subject,
        string body, CancellationToken cancellationToken);
    
}