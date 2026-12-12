using AuthenticationService.Application.Command;
using AuthenticationService.Application.Dto;
using AuthenticationService.Domain;
using Contracts.Events;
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

    public static UserRegistered ToUserRegistered(RegisterDto dto, Guid id, DateTime createdAt) =>
        new UserRegistered(
            FullName: dto.FullName,
            Email: dto.Email,
            Phone: dto.Phone,
            AccountId: id,
            createdAt: createdAt
        );
    

    
}