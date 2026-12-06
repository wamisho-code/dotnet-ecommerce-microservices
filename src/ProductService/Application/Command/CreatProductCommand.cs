using MediatR;
using ProductService.Application.Dto;

namespace ProductService.Application.Command;

public record CreatProductCommand:IRequest<ProductResponseDto>
{
    public CreateProductDto Dto { get; set; }
    public Guid SellerId { get; set; }
}