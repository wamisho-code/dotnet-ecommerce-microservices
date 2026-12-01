using MediatR;
using ProductService.Application.Dto;

namespace ProductService.Application.Command;

public record ChangePriceCommand(Guid id,ChangePriceDto Dto):IRequest;