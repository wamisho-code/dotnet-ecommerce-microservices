using MediatR;

namespace UserService.Application.Command;

public record CreateUserCommand(
    Guid AuthAccountId,
    string FullName,
    string Email,
    string Phone,
    DateTime CreatedAt
    ):IRequest;