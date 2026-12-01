using MediatR;
using ProductService.Application.Dto;

namespace ProductService.Application.Command;

public record UpdateProductDetailsCommand(Guid id,UpdateProductDetailsDto Dto):IRequest;