using AuthenticationService.Application.Dto;
using AuthenticationService.Domain;

namespace AuthenticationService.Application.Repository;

public interface ITokenService
{
    LoginResponseDto GenerateToken(AuthAccount account);
}