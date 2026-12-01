using MediatR;
using ProductService.Application.Dto;

namespace ProductService.Application.Query;

public record GetAllProductsQuery():IRequest<List<ProductResponseDto>>;