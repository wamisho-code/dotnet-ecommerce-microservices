using MediatR;

namespace ProductService.Application.Command;

public record ActivateProductCommand(Guid ProductId,Guid OwnerId):IRequest;