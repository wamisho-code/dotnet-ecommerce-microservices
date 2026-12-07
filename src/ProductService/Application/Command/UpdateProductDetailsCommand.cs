using MediatR;
using ProductService.Application.Dto;

namespace ProductService.Application.Command;

public record UpdateProductDetailsCommand(Guid ProductId,Guid OwnerId,UpdateProductDetailsDto Dto):IRequest;