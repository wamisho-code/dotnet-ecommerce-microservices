using MediatR;
using ProductService.Application.Dto;

namespace ProductService.Application.Query;

public record GetMyProductQuery(Guid userId):IRequest<List<ProductResponseDto>>;