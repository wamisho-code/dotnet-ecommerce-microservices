using MediatR;
using ProductService.Application.Dto;

namespace ProductService.Application.Command;

public record ChangePriceCommand(Guid ProductId,Guid  OwnerId,ChangePriceDto Dto):IRequest;