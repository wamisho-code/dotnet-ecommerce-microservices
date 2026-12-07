using MediatR;

namespace ProductService.Application.Command;

public record DeActivateProductCommand(Guid ProductId,Guid OwnerId):IRequest;