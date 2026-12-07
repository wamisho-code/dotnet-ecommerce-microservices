using MediatR;

namespace ProductService.Application.Command;

public record DeleteProductCommand:IRequest<bool>
{
    public Guid productId { get; set; }
    public Guid ownerId { get; set; }
}