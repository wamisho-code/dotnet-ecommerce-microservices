using MediatR;
using ProductService.Application.Dto;

namespace ProductService.Application.Query;

public record GetAllProductsQuery(Guid UserId):IRequest<List<ProductResponseDto>>;