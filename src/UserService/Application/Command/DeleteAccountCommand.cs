using MediatR;

namespace UserService.Application.Command;

public record DeleteAccountCommand(Guid id):IRequest<bool>;