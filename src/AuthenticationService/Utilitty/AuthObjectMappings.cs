using AuthenticationService.Application.Command;
using AuthenticationService.Application.Dto;
using AuthenticationService.Domain;
using Microsoft.AspNetCore.Identity;

namespace AuthenticationService.Utilitty;

public static class AuthObjectMappings
{
    public static AuthAccount ToAuthAccount(RegisterDto dto, string passwordHash) =>
        AuthAccount.Create(dto.Email, passwordHash);

    public static RegisterCommand ToRegisterCommand(RegisterDto dto) =>
        new RegisterCommand(dto);

    public static LoginCommand ToLoginCommand(LoginRequestDto dto) =>
        new LoginCommand(dto);
}