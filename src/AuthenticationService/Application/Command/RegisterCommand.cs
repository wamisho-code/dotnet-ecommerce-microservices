using AuthenticationService.Application.Dto;
using MediatR;

namespace AuthenticationService.Application.Command;

public record RegisterCommand(RegisterDto Dto):IRequest<Guid>;