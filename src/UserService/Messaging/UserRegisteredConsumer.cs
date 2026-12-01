using Contracts.Events;
using MassTransit;
using MediatR;
using UserService.Utility;

namespace UserService.Messaging;

public class UserRegisteredConsumer:IConsumer<UserRegistered>
{
    private readonly IMediator _mediator;
    private readonly ILogger<UserRegisteredConsumer> _logger;

    public UserRegisteredConsumer(IMediator mediator, ILogger<UserRegisteredConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<UserRegistered> context)
    {
        try
        {
            var message = context.Message;
            _logger.LogInformation(
                $"UserRegistered  with" +
                $"\nId {message.AccountId}" +
                $"\nName:{message.FullName}" +
                $"\nEmail:{message.Email}" +
                $"\nPhone:{message.Phone}" +
                $"\nCreatedAt:{message.createdAt}"
                );
            var command = UserObjectMappings.ToCreateUserCommand(message);
            await _mediator.Send(command,context.CancellationToken);
        }
        catch (Exception e)
        {
           _logger.LogError(e,e.Message);
        }
    }
}