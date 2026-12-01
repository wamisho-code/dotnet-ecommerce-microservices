using MediatR;

namespace ProductService.Application.Command;

public record DeActivateProductCommand(Guid id):IRequest;