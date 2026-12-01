using MediatR;
using ProductService.Application.Dto;

namespace ProductService.Application.Query;

public record GetProductByIdQuery:IRequest<ProductResponseDto>
{
    public Guid id { get; set; }
};