using AuthenticationService.Application.Dto;
using MediatR;

namespace AuthenticationService.Application.Command;

public record LoginCommand(LoginRequestDto Dto):IRequest<LoginResponseDto>;