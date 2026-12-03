using MediatR;
using ProductService.Application.Dto;

namespace ProductService.Application.Query;

public record VerifyProductQuery(VerifyProductRequestDto Dto):IRequest<bool>;