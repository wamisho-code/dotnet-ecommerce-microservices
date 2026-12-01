using NotificationService.Application.Repository;

namespace NotificationService.Infrastructure.Email;

public class EmailSenderRepository:IEmailSenderRepository
{
    private readonly ILogger<EmailSenderRepository> _logger;

    public EmailSenderRepository(ILogger<EmailSenderRepository> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string to, string subject, 
        string body, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "EMAIL SENT\n   To: {To}\n   Subject: {Subject}\n   Body: {Body}",
            to, subject, body);
        return Task.CompletedTask;
    }
}