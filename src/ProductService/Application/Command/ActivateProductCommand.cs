using MediatR;

namespace ProductService.Application.Command;

public record ActivateProductCommand(Guid id):IRequest;