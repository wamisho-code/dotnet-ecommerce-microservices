using AuthenticationService.Application.Command;
using AuthenticationService.Application.Repository;
using AuthenticationService.Domain;
using AuthenticationService.Utilitty;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AuthenticationService.Application.Handler;

public class RegisterHandler:IRequestHandler<RegisterCommand,Guid>
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordService _passwordService;

    public RegisterHandler(IAuthRepository authRepository,
        IPasswordService passwordService)
    {
        _authRepository = authRepository;
        _passwordService=passwordService;
    }

    public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var dto = request.Dto;
            var hashedPassword = _passwordService.Hash(dto.Password);
            var account = AuthObjectMappings.ToAuthAccount(request.Dto,hashedPassword);
            _authRepository.AddAsync(account, cancellationToken);
            return account.Id;
        }
        catch (Exception e)
        {
            throw AuthenticationException.SomethingWentWrong(e);
        }
    }
}