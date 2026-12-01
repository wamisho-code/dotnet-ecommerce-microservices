using AuthenticationService.Application.Command;
using AuthenticationService.Application.Repository;
using AuthenticationService.Domain;
using AuthenticationService.Utilitty;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AuthenticationService.Application.Handler;

public class RegisterHandler:IRequestHandler<RegisterCommand,Guid>
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordService _passwordService;
    private readonly IPublishEndpoint _publishEndpoint;

    public RegisterHandler(IAuthRepository authRepository,
        IPasswordService passwordService,IPublishEndpoint publishEndpoint)
    {
        _authRepository = authRepository;
        _passwordService=passwordService;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var accountExist = await _authRepository.GetByEmailAsync(request.Dto.Email, cancellationToken);
            if (accountExist != null)
                throw AuthenticationException.EmailAlreadyExists();
            var dto = request.Dto;
            var hashedPassword = _passwordService.Hash(dto.Password);
            var account = AuthObjectMappings.ToAuthAccount(request.Dto, hashedPassword);
            await _authRepository.AddAsync(account, cancellationToken);
            var message = AuthObjectMappings.ToUserRegistered(dto, account.Id, account.CreatedAt);
            await _publishEndpoint.Publish(message, cancellationToken);
            return account.Id;
        }
        catch (AuthenticationException ae)
        {
            throw;
        }
        catch (Exception e)
        {
            throw AuthenticationException.SomethingWentWrong(e);
        }
    }
}