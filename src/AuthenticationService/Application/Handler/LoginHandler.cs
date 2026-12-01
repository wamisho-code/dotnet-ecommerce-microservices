using AuthenticationService.Application.Command;
using AuthenticationService.Application.Dto;
using AuthenticationService.Application.Repository;
using AuthenticationService.Domain;
using MediatR;

namespace AuthenticationService.Application.Handler;

public class LoginHandler:IRequestHandler<LoginCommand,LoginResponseDto>
{
    private readonly IAuthRepository _authRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordService _passwordService;

    public LoginHandler(IAuthRepository authRepository, ITokenService tokenService,
        IPasswordService passwordService)
    {
        _authRepository = authRepository;
        _tokenService = tokenService;
        _passwordService = passwordService;
    }

    public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var email = request.Dto.Email.Trim().ToLowerInvariant();
            var account = await _authRepository.GetByEmailAsync(email, cancellationToken);
            
            if (account is null || !_passwordService.Verify(account.PasswordHash, request.Dto.Password))
                throw AuthenticationException.InvalidCredentials();
            return _tokenService.GenerateToken(account);
            
        }
        catch (Exception e)
        {
           throw AuthenticationException.SomethingWentWrong(e);
        }
    }
}