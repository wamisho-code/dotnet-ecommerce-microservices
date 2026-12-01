using MediatR;

namespace ProductService.Application.Command;

public record DeleteProductCommand:IRequest<bool>
{
    public Guid id { get; set; }
}